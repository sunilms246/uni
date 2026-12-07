# Privacy and Voice Data Handling

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document how microphone audio, voice transcripts, and TTS outputs are handled, stored, and protected for trainee privacy.

---

## 1. Local-Only Audio Processing

- **No Cloud Telemetry or Speech Upload:** Both `faster-whisper` (`tiny.en`) and `piper-tts` (`en_US-lessac-medium.onnx`) execute locally on the workstation CPU (`voice_unity_bridge.py` L131, L187). No audio or transcripts leave the local machine.
- **Unity Analytics:** `com.unity.modules.unityanalytics` is present as a built-in engine module in `Packages/manifest.json`, while `ProjectSettings/UnityConnectSettings.asset` governs editor service settings; no custom analytics calls exist in `Assets/Scripts/*.cs`.

---

## 2. Audio & Transcript Lifecycle

| Artifact | Content | Storage Location | Retention |
|---|---|---|---|
| **Trainee Microphone Audio** | `16 kHz` `float32` mono PCM | RAM (`queue.Queue` `q`, `buf` list) | **Ephemeral:** Discarded immediately after `2.5 s` chunk transcription or `drain_queue()`. Never written to disk. |
| **Trainee Speech Transcript** | UTF-8 recognized English string | Python stdout, UDP `5006` datagram, Unity `PlayerSubtitleText` | **Ephemeral:** Displayed for `5.0 s` (`playerCaptionDuration`) then cleared (`""`). Never logged to disk by Unity or Python. |
| **AI Speech Audio (`out.wav`)** | Synthesized Piper TTS safety guidance | `voice-safety-trainer/out.wav` | **Transient Disk File:** Overwritten on each AI utterance; gitignored (`voice-safety-trainer/*.wav`). Contains AI prompts only, never user voice. |

---

## 3. Microphone Mute Control

- Pressing `V` in Unity immediately sets `_isMuted` and sends `{"type": "toggle_mute"}` to Python (`VoiceHUDController.cs` L261–266).
- In `voice_unity_bridge.py` (L95–97), `mic_callback` checks `if not is_muted:` before enqueueing audio frames, ensuring muted audio is not buffered or transcribed. *(Note: `sd.InputStream` remains open at the OS driver level while muted; it simply drops incoming buffers in the callback.)*

---

## 4. Related Documents

- [User Data and Profiles](../02-REQUIREMENTS-AND-USERS/user-data-and-profiles.md)
- [Speech Recognition and VAD Pipeline](../07-ALGORITHMS-AND-AI/speech-recognition-and-vad-pipeline.md)
