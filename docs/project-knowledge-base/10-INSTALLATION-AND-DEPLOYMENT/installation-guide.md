# Installation Guide

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Provide step-by-step setup instructions for a new developer cloning `Mynew` on Windows.

---

## 1. Clone the Repository

```bash
git clone https://github.com/sunilms246/uni.git Mynew
cd Mynew
```

*(Ensure `git` is available on `PATH` so Unity Package Manager can fetch `com.coplaydev.unity-mcp`.)*

---

## 2. Set Up the Unity 6 Project

1. Open **Unity Hub** and add the cloned `Mynew` folder.
2. Select Unity Editor **`6000.6.2f1`** (`ProjectSettings/ProjectVersion.txt`).
3. Open the project. Unity resolves packages from `Packages/manifest.json` and `Packages/packages-lock.json`.
4. Open `Assets/Scenes/SampleScene.unity`.
5. On initial script compilation/domain reload, `WeldingTrainingAutoBuild` (`[InitializeOnLoad]`) runs automatically and saves `SampleScene` (logging to `Temp/welding_build_log.txt`). You can also trigger it manually via **`Tools > Welding Training > Re-run Build Now`**.

---

## 3. Set Up the Python Voice Safety Trainer (`voice-safety-trainer/`)

Commands from `voice-safety-trainer/README.md` and `run_voice_bridge.bat`:

```bat
cd voice-safety-trainer
python -m venv venv
venv\Scripts\activate.bat
pip install -r requirements.txt
```

### Download the Piper Voice Model (into `voice-safety-trainer/voices/`)
```bat
python -m piper.download_voices en_US-lessac-medium --data-dir voices
```
*(This downloads `en_US-lessac-medium.onnx` and `en_US-lessac-medium.onnx.json` into `voice-safety-trainer/voices/`, matching the gitignored setup.)*

### Optional: Set Up Ollama for Standalone Coaching Scripts
Only required if you intend to run `assistant.py`, `training.py`, or `live.py`:
1. Install Ollama locally.
2. Pull the configured model:
```bat
ollama pull llama3.2:1b
```

---

## 4. Optional: Regenerate Alarm Audio

If `Assets/Audio/emergency_alarm.wav` ever needs regeneration:
```bat
python Assets\Audio\make_alarm.py
```

---

## 5. Related Documents

- [System Requirements](./system-requirements.md)
- [Unity and Python Dependencies](./unity-and-python-dependencies.md)
- [Running the Project](./running-the-project.md)
