# Unity Voice Safety Integration Guide

## Overview
This system integrates real-time offline AI voice recognition, conversational safety guidance, and synchronized in-game HUD captions into the Unity Welding & Fire Safety project.

---

## Architecture

1. **Speech-to-Text (STT):** `faster-whisper` (`tiny.en`, int8 quantization) continuously processes microphone audio chunks (~2.5s) with Voice Activity Detection (VAD).
2. **Real-Time Network Bridge:** Python communicates bidirectionally with Unity via UDP sockets:
   - **Port 5005:** Python listens for Unity events (ping, mute toggle, scenario state).
   - **Port 5006:** Unity listens for player speech captions, AI responses, and microphone status packets.
3. **Conversational Safety Intelligence:** Freeform intent matching identifies reports of fire, smoke, electrical arcs, gas leaks, welding hazards, and evacuation routes.
4. **Text-to-Speech (TTS):** `piper-tts` (`en_US-lessac-medium`) speaks dynamic audio responses aloud into the trainee's headset/speakers.
5. **Interactive Unity HUD:** `VoiceHUDController.cs` automatically generates an industrial HUD with live captions, pulsing mic indicator, and clickable/keyboard controls.

---

## How to Run

1. Open the Unity project (`Mynew`) and press **Play** in `SampleScene`.
2. Open a terminal or double-click:
   `C:\Users\Sunil\Mynew\voice-safety-trainer\run_voice_bridge.bat`
3. Speak into your microphone!

---

## Controls
- **Voice Hotkey [V]:** Toggles microphone mute / listening mode.
- **HUD [Mute Button]:** Click the on-screen mic badge to toggle audio capture.
- **HUD [Clear Button]:** Dismisses active captions from the screen.
