# System Requirements

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Specify hardware, OS, Unity Editor, Python runtime, and optional service prerequisites derived from `Mynew` manifests and scripts.

---

## 1. Software Prerequisites

| Component | Required Version / Details | Source Reference |
|---|---|---|
| **Operating System** | Windows (64-bit; `StandaloneWindows64` build target and `.bat` launcher) | `WeldingTraining.PlayModeTests.csproj`, `voice-safety-trainer/run_voice_bridge.bat` |
| **Unity Editor** | **Unity `6000.6.2f1`** (`770e33f6875c`) via Unity Hub | `ProjectSettings/ProjectVersion.txt` |
| **Python** | **Python 3.11** (recommended in `voice-safety-trainer/README.md`) | `voice-safety-trainer/README.md` (L13) |
| **Git** | Standard Git (for `com.coplaydev.unity-mcp` git dependency resolution in Unity Package Manager) | `Packages/manifest.json` (L3) |
| **Ollama (Optional)** | Only needed if running standalone LLM scripts (`assistant.py`, `training.py`, `live.py`) with `llama3.2:1b` | `voice-safety-trainer/README.md` (L15) |

---

## 2. Hardware & Local Assets

- **Microphone & Audio Output:** Required by `sounddevice` (`16000 Hz` mono input, audio output for Piper TTS and Unity 3D audio).
- **CPU / GPU:** `faster-whisper` runs on **CPU** (`device="cpu"`, `compute_type="int8"`), so no NVIDIA CUDA GPU is required for the voice bridge. Unity 6 URP requires a DirectX/Vulkan-capable GPU for 3D rendering.
- **Disk Space:** Local Piper voice model `en_US-lessac-medium.onnx` (`~63.2 MB`) + `faster-whisper` `tiny.en` cached HuggingFace/CTranslate2 weights + Unity `Library/` cache.

---

## 3. Related Documents

- [Installation Guide](./installation-guide.md)
- [Unity and Python Dependencies](./unity-and-python-dependencies.md)
- [Running the Project](./running-the-project.md)
