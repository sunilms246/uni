"""Generates a fire-alarm two-tone beep WAV for the emergency system.

Run once with:  python Assets/Audio/make_alarm.py
Writes: Assets/Audio/emergency_alarm.wav

Pure stdlib (wave + math), so it needs no numpy. The tone is the
standard alternating high/low warble used on evacuation alarms.
"""
import math
import os
import struct
import wave

SAMPLE_RATE = 44100
DURATION = 4.0          # seconds; loops seamlessly
HIGH_HZ = 880.0
LOW_HZ = 620.0
TONE_SECONDS = 0.35     # each half of the warble
AMPLITUDE = 0.42

out_path = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                        "emergency_alarm.wav")

total = int(SAMPLE_RATE * DURATION)
frames = bytearray()

for i in range(total):
    t = i / SAMPLE_RATE

    # Alternate tone every TONE_SECONDS. The phase is reset at each switch
    # so the warble starts cleanly instead of clicking mid-cycle.
    slot = int(t / TONE_SECONDS)
    phase_in_slot = (t - slot * TONE_SECONDS) / TONE_SECONDS
    freq = HIGH_HZ if slot % 2 == 0 else LOW_HZ

    # Short attack/release ramp (~8ms) stops the edges from popping.
    env = 1.0
    ramp = 0.008 * SAMPLE_RATE
    ramp_pos = (t - slot * TONE_SECONDS) * SAMPLE_RATE
    if ramp_pos < ramp:
        env = ramp_pos / ramp
    tail_pos = (TONE_SECONDS - phase_in_slot) * SAMPLE_RATE
    if tail_pos < ramp:
        env = min(env, tail_pos / ramp)

    sample = math.sin(2.0 * math.pi * freq * (t - slot * TONE_SECONDS))
    value = sample * AMPLITUDE * env

    # Square-ish wave: add a third harmonic to give it the harsh buzzer timbre.
    value += 0.18 * math.sin(6.0 * math.pi * freq * (t - slot * TONE_SECONDS)) * env
    value = max(-1.0, min(1.0, value))

    frames += struct.pack("<h", int(value * 32767))

with wave.open(out_path, "wb") as w:
    w.setnchannels(1)
    w.setsampwidth(2)
    w.setframerate(SAMPLE_RATE)
    w.writeframes(bytes(frames))

print("wrote", out_path, os.path.getsize(out_path), "bytes")