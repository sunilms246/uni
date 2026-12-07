# Running the Project

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Explain how to launch the complete `Mynew` simulation with and without the Python Voice Bridge, and list all runtime controls.

---

## 1. Recommended Startup Sequence (Full Voice + Unity Mode)

### Step 1: Start the Python Voice Safety Bridge
Double-click `C:\Users\Sunil\Mynew\voice-safety-trainer\run_voice_bridge.bat`, or run in PowerShell/CMD:
```bat
cd voice-safety-trainer
call venv\Scripts\activate.bat
python voice_unity_bridge.py
```
Wait until the console prints:
- `Listening for Unity on UDP port 5005`
- `Sending movie captions to Unity on UDP port 5006`
- `Whisper model ready! Listening to microphone...`

*(First run downloads `tiny.en` Whisper weights if not already cached locally.)*

### Step 2: Start Unity Simulation
1. Open `C:\Users\Sunil\Mynew` in Unity **`6000.6.2f1`**.
2. Load `Assets/Scenes/SampleScene.unity`.
3. Press **Play**.
4. Within `2.0 s`, Scenario 1 (Fire Outbreak) starts automatically, the top-left objective checklist appears, and `VoiceHUDController` syncs with the Python bridge over UDP.

---

## 2. Running Unity Standalone (Without Voice Bridge)

Unity runs cleanly **without** `voice_unity_bridge.py` running:
- All 3 scenarios, spatial 3D alarms/hiss/sparks, bottom-center interaction prompts, top-left objectives, and bottom-center `Safety AI:` text subtitles still display normally.
- UDP packets sent to `127.0.0.1:5005` are simply ignored by the OS; no microphone STT or Piper TTS audio plays.

---

## 3. Running Standalone Python Modes (Without Unity)

- **Voice Safety Assistant (Whisper + Ollama + Piper):**
  ```bat
  cd voice-safety-trainer
  call venv\Scripts\activate.bat
  python assistant.py
  ```
- **Piper TTS Smoke Test:**
  ```bat
  python test_tts.py
  ```
- **Console STT + Ollama Prototype:**
  ```bat
  python live.py
  ```

---

## 4. Quick-Reference Runtime Controls

| Key | Action |
|---|---|
| `W` `A` `S` `D` + `Mouse` | Walk and look around |
| `Left Shift` | Sprint |
| `Space` | Jump (or spray extinguisher if held) |
| `F` | Pick up / drop welding torch (or silence emergency button when alarm is active) |
| `E` | Pick up / put down extinguisher, shut off gas valves, or trip/reset MCB breaker |
| `Left Click` | Spray extinguisher (when held) |
| `V` | Mute / unmute voice microphone |
| `R` | Reset all 3 drills and restart Scenario 1 |
| `G` | Manually toggle/test Gas Leakage scenario |

---

## 5. Related Documents

- [Installation Guide](./installation-guide.md)
- [Input Bindings and Controls](../05-DATABASE-AND-APIS/input-bindings-and-controls.md)
- [Troubleshooting](../11-MAINTENANCE-AND-OPERATIONS/troubleshooting.md)
