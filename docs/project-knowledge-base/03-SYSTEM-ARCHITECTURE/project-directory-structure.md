# Project Directory Structure

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Map the complete repository layout on disk, distinguishing tracked project sources from Unity-generated caches and gitignored artifacts.

---

## 1. Repository Root Tree (`C:\Users\Sunil\Mynew`)

```text
Mynew/
├── .gitignore                          # Unity + Python + Screenshot + /My project/ exclusions
├── opencode.json                       # Local agent & Unity MCP endpoint config (http://127.0.0.1:8080/mcp)
├── Mynew.slnx                          # Generated Visual Studio solution (gitignored)
├── Assembly-CSharp.csproj              # Generated runtime C# project (gitignored)
├── Assembly-CSharp-Editor.csproj       # Generated editor C# project (gitignored)
├── WeldingTraining.PlayModeTests.csproj# Stale generated test csproj (Assets/Tests missing)
│
├── Assets/                             # Unity project assets & C# scripts
│   ├── InputSystem_Actions.inputactions# Default Input System action map asset
│   ├── Readme.asset                    # URP Empty Template readme asset
│   ├── Animations/
│   │   └── PlayerAnimator.controller   # Generated Idle/Walk/Run Animator Controller
│   ├── Audio/
│   │   ├── emergency_alarm.wav         # 4.0 s dual-tone 880/620 Hz alarm WAV
│   │   └── make_alarm.py               # Python stdlib script that generated emergency_alarm.wav
│   ├── Characters/
│   │   ├── X Bot.fbx                   # Mixamo humanoid character mesh & avatar
│   │   └── Animations/                 # Mixamo locomotion clips
│   │       ├── Running.fbx
│   │       ├── Unarmed Idle.fbx
│   │       └── Walking.fbx
│   ├── Editor/
│   │   ├── FireAlarmPromptSetup.cs     # Creates FireAlarmPromptCanvas UI
│   │   └── WeldingTraining/            # 13 idempotent scene/rig/material builder scripts
│   ├── Materials/                      # Torch, FireExitSignPanel, and 38 WeldingTraining/*.mat files
│   ├── Meshes/WeldingTraining/
│   │   └── FireExtinguisher_Hose.asset # Baked Catmull-Rom hose mesh asset
│   ├── Models/                         # 8 WeldingTorch_*.asset mesh parts
│   ├── Scenes/
│   │   └── SampleScene.unity           # Sole active scene in EditorBuildSettings
│   ├── Screenshots/                    # Gitignored automation/verification PNG screenshots
│   ├── Scripts/                        # 15 runtime C# MonoBehaviours & utilities
│   ├── Settings/                       # URP PC/Mobile pipeline & renderer assets, Volume profiles
│   ├── Textures/                       # FireExitSignReference.png, Fire/Smoke particle sprites
│   └── TutorialInfo/                   # Unity URP template Readme helper scripts & icons
│
├── Packages/
│   ├── manifest.json                   # Unity package dependencies (URP, InputSystem, Unity-MCP, etc.)
│   └── packages-lock.json              # Resolved package lockfile
│
├── ProjectSettings/                    # 25 Unity engine & project configuration `.asset`/`.json`/`.txt` files
│
├── voice-safety-trainer/               # Offline Python AI voice recognition & TTS service
│   ├── .gitignore
│   ├── README.md                       # Earlier Ollama + Whisper + Piper overview
│   ├── VOICE_INTEGRATION_GUIDE.md      # Unity UDP bridge guide
│   ├── requirements.txt                # faster-whisper, sounddevice, numpy, ollama, piper-tts
│   ├── run_voice_bridge.bat            # Windows launcher activating venv & running voice_unity_bridge.py
│   ├── voice_unity_bridge.py           # Active bidirectional UDP bridge for Unity
│   ├── assistant.py                    # Standalone Ollama + Piper safety assistant
│   ├── training.py                     # Legacy UDP scenario scorer with Ollama coaching
│   ├── live.py                         # Minimal Whisper + Ollama console prototype
│   ├── test_tts.py                     # Piper TTS smoke test
│   ├── out.wav                         # Last synthesized TTS audio output
│   ├── voices/                         # Gitignored Piper ONNX model (`en_US-lessac-medium.onnx` + `.json`)
│   └── venv/                           # Gitignored Python virtual environment
│
├── docs/project-knowledge-base/        # This permanent technical knowledge base
│
└── [Unity/IDE/Duplicate Local Folders - Gitignored]
    ├── Library/
    ├── Logs/
    ├── UserSettings/
    ├── .vscode/
    └── My project/                     # Duplicate/nested project ignored via .gitignore
```

---

## 2. Source-Code References

- `.gitignore`
- `ProjectSettings/EditorBuildSettings.asset`
- `Packages/manifest.json`

---

## 3. Related Documents

- [File and Folder Reference](../06-IMPLEMENTATION/file-and-folder-reference.md)
- [Technology Stack](./technology-stack.md)
- [Dependency Reference](../12-REFERENCE-AND-APPENDICES/dependency-reference.md)
