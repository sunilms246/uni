# Dependency Reference

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Complete reference of Unity packages (`Packages/manifest.json` & `Packages/packages-lock.json`), Python packages (`voice-safety-trainer/requirements.txt`), and external model assets.

---

## 1. Unity Package Dependencies (`Packages/manifest.json`)

### Top-Level Packages
- `com.coplaydev.unity-mcp`: `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#v10.0.0` (hash `d49ae2953580f3481beb1e084a1da2682f0b5610` in lockfile)
- `com.unity.ai.navigation`: `2.0.14`
- `com.unity.collab-proxy`: `2.13.6`
- `com.unity.ide.rider`: `3.0.38`
- `com.unity.ide.visualstudio`: `2.0.26`
- `com.unity.inputsystem`: `1.20.0`
- `com.unity.render-pipelines.universal`: `17.6.0`
- `com.unity.test-framework`: `1.8.0`
- `com.unity.timeline`: `6.6.0`
- `com.unity.visualscripting`: `1.9.12`

### Transitive Lockfile Highlights (`Packages/packages-lock.json`)
- `com.unity.burst`: `2.0.0`
- `com.unity.collections`: `6.6.0`
- `com.unity.ext.nunit`: `2.1.0`
- `com.unity.graph-authoring`: `1.0.0`
- `com.unity.nuget.newtonsoft-json`: `3.0.2` (pulled by `unity-mcp`)

### Built-In Unity Modules (`1.0.0`)
`accessibility`, `adaptiveperformance`, `ai`, `androidjni`, `animation`, `assetbundle`, `audio`, `cloth`, `director`, `imageconversion`, `imgui`, `jsonserialize`, `particlesystem`, `physics`, `physics2d`, `physicscore2d`, `screencapture`, `terrain`, `terrainphysics`, `tetgen`, `tilemap`, `timelinefoundation`, `ui`, `uielements`, `umbra`, `unityanalytics`, `unitywebrequest`, `unitywebrequestassetbundle`, `unitywebrequestaudio`, `unitywebrequesttexture`, `unitywebrequestwww`, `vectorgraphics`, `vehicles`, `video`, `wind`, `xr`.

---

## 2. Python Package Dependencies (`voice-safety-trainer/requirements.txt`)

- `faster-whisper`
- `sounddevice`
- `numpy`
- `ollama` *(used by `assistant.py`, `training.py`, `live.py`)*
- `piper-tts`

---

## 3. Pre-Trained Binary Model & Character Assets

- `voice-safety-trainer/voices/en_US-lessac-medium.onnx` (`63,201,294` bytes) + `.onnx.json` (`4,885` bytes) — Piper TTS voice model (gitignored).
- `Assets/Characters/X Bot.fbx`, `Unarmed Idle.fbx`, `Walking.fbx`, `Running.fbx` — Mixamo humanoid rig and locomotion clips.

---

## 4. Related Documents

- [Technology Stack](../03-SYSTEM-ARCHITECTURE/technology-stack.md)
- [Unity and Python Dependencies](../10-INSTALLATION-AND-DEPLOYMENT/unity-and-python-dependencies.md)
