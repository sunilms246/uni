import json
import queue
import re
import socket
import subprocess
import sys
import threading
import time
import wave
import numpy as np
import sounddevice as sd
from faster_whisper import WhisperModel

# ----------------- CONFIGURATION -----------------
DEVICE = None
SR = 16000
CHUNK_SEC = 2.5
VOICE = "en_US-lessac-medium"
PORT_IN = 5005     # Python receives from Unity
PORT_OUT = 5006    # Python sends to Unity
UNITY_IP = "127.0.0.1"

# Audio energy noise gate threshold (filters out silence, clicks, breathing)
NOISE_GATE_RMS = 0.015

# Common Whisper hallucinations triggered by noise or room silence
NOISE_HALLUCINATIONS = {
    "thank you", "thanks for watching", "see you guys", "bye", "subtitles",
    "you", "thank you so much", "this theorem", "amara.org", "watching",
    "laughter", "applause", "music", "sigh", "that one", "why is this",
    "why is", "thank you so much for having me", "see you", "goodbye"
}

# ----------------- SAFETY KNOWLEDGE BASE -----------------
# Only respond when a relevant question, hazard, or safety topic is spoken
EMERGENCY_RULES = [
    {
        "keywords": ["fire", "flame", "flames", "burning", "blaze"],
        "reply": "Fire alert confirmed! Pull the emergency alarm. Retrieve the nearest CO2 or dry chemical extinguisher. Keep your back to the exit and aim at the base of the fire."
    },
    {
        "keywords": ["smoke", "fume", "fumes", "suffocating"],
        "reply": "Heavy smoke reported! Stay low where the air is clearer. Do not inhale toxic fumes. Evacuate toward the emergency exit."
    },
    {
        "keywords": ["extinguisher", "spray", "foam", "co2", "put out", "tackle"],
        "reply": "Extinguisher protocol: Remember PASS — Pull pin, Aim at base, Squeeze trigger, and Sweep side to side. Keep a clear exit behind you."
    },
    {
        "keywords": ["spark", "sparks", "electric", "shock", "mcb", "circuit", "breaker", "voltage", "panel", "board"],
        "reply": "Electrical hazard active! Do not touch metal surfaces or use water. Isolate the power immediately by tripping the main circuit breaker on the wall panel."
    },
    {
        "keywords": ["gas", "cylinder", "bottle", "bottles", "argon", "acetylene", "leak", "pressure", "hoses", "hose"],
        "reply": "Gas hazard warning! Turn off cylinder valve handwheels clockwise to isolate fuel flow. Eliminate all ignition sources and ensure ventilation."
    },
    {
        "keywords": ["torch", "welding", "weld", "hot work"],
        "reply": "Welding safety protocol: Ensure protective leather gloves and shade helmet are worn. Clear all flammables within 10 meters of the hot work zone."
    },
    {
        "keywords": ["exit", "stairs", "leave", "run", "evacuate", "escape", "door", "where do i go", "where is the door"],
        "reply": "Evacuation route active! Follow the green emergency exit signs to the West door. Proceed to the outdoor assembly point and report to the safety supervisor."
    },
    {
        "keywords": ["supervisor", "call", "help", "alarm", "button", "emergency"],
        "reply": "Emergency call logged! The supervisor and fire response team have been alerted. Stand clear of immediate danger."
    },
    {
        "keywords": ["hurt", "injured", "bleed", "bleeding", "fell", "fall", "burns", "medic", "first aid"],
        "reply": "Medical emergency! Do not move injured personnel unless in immediate danger. First aid kit is stationed next to the safety exit."
    }
]

# ----------------- NETWORK SETUP -----------------
sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
try:
    sock.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
except Exception:
    pass
sock.bind(("0.0.0.0", PORT_IN))

def send_to_unity(data_dict):
    try:
        msg = json.dumps(data_dict)
        sock.sendto(msg.encode("utf-8"), (UNITY_IP, PORT_OUT))
    except Exception as e:
        print(f"[Bridge] Error sending to Unity: {e}")

# ----------------- STATE & AUDIO -----------------
q = queue.Queue()
is_muted = False
is_speaking = False

def mic_callback(indata, frames, time_info, status):
    if not is_muted:
        q.put(indata[:, 0].copy())

def drain_queue():
    while not q.empty():
        try:
            q.get_nowait()
        except queue.Empty:
            break

def calculate_rms(audio_chunk):
    return float(np.sqrt(np.mean(np.square(audio_chunk))))

def clean_text(text):
    text = re.sub(r"[*#_`>\-]+", " ", text)
    text = re.sub(r"\b\d+[.)]\s*", "", text)
    return re.sub(r"\s+", " ", text).strip()

def speak_audio(text):
    global is_speaking
    text = clean_text(text)
    if not text:
        return

    is_speaking = True
    print(f"\n[Safety AI Speaking]: \"{text}\"")
    send_to_unity({
        "type": "system_caption",
        "sender": "Safety AI",
        "text": text,
        "timestamp": time.time()
    })
    send_to_unity({"type": "status", "state": "speaking"})

    try:
        subprocess.run(
            [sys.executable, "-m", "piper", "-m", VOICE, "--data-dir", "voices", "-f", "out.wav"],
            input=text.encode("utf-8"), check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL
        )
        with wave.open("out.wav", "rb") as w:
            sr = w.getframerate()
            audio_data = np.frombuffer(w.readframes(w.getnframes()), dtype=np.int16)
        sd.play(audio_data, sr)
        sd.wait()
    except Exception as e:
        print(f"[TTS Error] {e}")

    drain_queue()
    is_speaking = False
    send_to_unity({"type": "status", "state": "listening"})

def find_safety_guidance(spoken_text):
    text_lower = spoken_text.lower().strip()
    for rule in EMERGENCY_RULES:
        if any(kw in text_lower for kw in rule["keywords"]):
            return rule["reply"]
    # Return None so we DO NOT speak for random noise, unrelated talk, or filler!
    return None

# ----------------- UNITY LISTENER THREAD -----------------
def listen_unity_commands():
    global is_muted, UNITY_IP
    while True:
        try:
            data, addr = sock.recvfrom(4096)
            UNITY_IP = addr[0]
            msg = json.loads(data.decode("utf-8"))
            cmd_type = msg.get("type", "")

            if cmd_type == "ping":
                send_to_unity({"type": "status", "state": "listening" if not is_muted else "muted"})
            elif cmd_type == "toggle_mute":
                is_muted = not is_muted
                print(f"[Bridge] Microphone Mute toggled: {is_muted}")
                send_to_unity({"type": "status", "state": "muted" if is_muted else "listening"})
            elif cmd_type == "speak":
                text = msg.get("text", "")
                if text:
                    threading.Thread(target=speak_audio, args=(text,), daemon=True).start()
        except Exception:
            time.sleep(0.1)

# ----------------- MAIN LOOP -----------------
def main():
    print("==================================================")
    print(" VOICE-SAFETY-TRAINER: UNITY AI BRIDGE RUNNING   ")
    print("==================================================")
    print(f" Listening for Unity on UDP port {PORT_IN}")
    print(f" Sending movie captions to Unity on UDP port {PORT_OUT}")
    print(" Loading Whisper speech recognition model...")

    model = WhisperModel("tiny.en", device="cpu", compute_type="int8")
    print(" Whisper model ready! Listening to microphone...")
    print(" Noise filter active: Ambient clicks and background noises will be rejected.")

    threading.Thread(target=listen_unity_commands, daemon=True).start()

    send_to_unity({"type": "status", "state": "listening"})
    
    # Startup announcement
    speak_audio("Emergency Voice System online. Ask questions or report hazards to receive guidance.")

    with sd.InputStream(device=DEVICE, samplerate=SR, channels=1, dtype="float32", callback=mic_callback):
        chunk_samples = int(SR * CHUNK_SEC)
        buf = []
        n = 0

        while True:
            try:
                data = q.get(timeout=0.2)
            except queue.Empty:
                continue

            buf.append(data)
            n += len(data)

            if n >= chunk_samples:
                audio = np.concatenate(buf)
                buf = []
                n = 0

                if is_speaking or is_muted:
                    continue

                # Level 1: Energy Noise Gate Check
                rms = calculate_rms(audio)
                if rms < NOISE_GATE_RMS:
                    # Too quiet / ambient room hum / mouse click -> ignore completely
                    continue

                # Level 2: Whisper Transcription with strict Voice Activity Detection
                segments, _ = model.transcribe(
                    audio, language="en", beam_size=1, vad_filter=True,
                    vad_parameters=dict(
                        threshold=0.55,
                        min_speech_duration_ms=350,   # Discard clicks < 350ms
                        min_silence_duration_ms=500,
                        speech_pad_ms=200
                    ),
                    condition_on_previous_text=False
                )
                spoken = " ".join(s.text.strip() for s in segments).strip()

                if not spoken or len(spoken) < 3:
                    continue

                # Level 3: Hallucination and Noise Filtering
                cleaned_lower = re.sub(r"[^a-zA-Z0-9\s]", "", spoken.lower()).strip()
                if cleaned_lower in NOISE_HALLUCINATIONS:
                    # Common background noise artifact -> skip
                    continue

                # Check if it has any meaningful safety context
                response = find_safety_guidance(spoken)

                # Send movie caption to Unity HUD for player speech
                print(f"\n[Player Spoke]: \"{spoken}\" (RMS: {rms:.4f})")
                send_to_unity({
                    "type": "player_caption",
                    "sender": "You",
                    "text": spoken,
                    "timestamp": time.time()
                })

                # Only respond if relevant safety guidance is found!
                if response:
                    send_to_unity({"type": "status", "state": "processing"})
                    threading.Thread(target=speak_audio, args=(response,), daemon=True).start()
                else:
                    print("[Bridge] No safety action required. Staying silent.")

if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n[Bridge] Shutting down cleanly.")
