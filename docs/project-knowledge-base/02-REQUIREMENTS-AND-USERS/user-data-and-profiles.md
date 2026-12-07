# User Data and Profiles

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document all user-related data fields, runtime state, transient audio data, and profile/persistence behavior in `Mynew`.

---

## 1. User Profile & Account Status

- **User Registration / Login:** `NOT APPLICABLE` — No registration, login, password, email, phone, or user profile entities exist in C# or Python.
- **User Database / Persistent Profiles:** `NOT APPLICABLE` — No SQL/NoSQL database, `PlayerPrefs` usage, or JSON save files exist for trainee profiles.

---

## 2. Transient Runtime User & Session Data

While a training session is running, the system holds **ephemeral in-memory state** representing the trainee's avatar, equipment, drill progress, and voice session:

| Data Category | Field / Variable | Type | Source Location | Retention / Lifetime |
|---|---|---|---|---|
| **Avatar Transform & Physics** | `transform.position`, `transform.rotation`, `_horizontal`, `_vertical`, `_yaw`, `_pitch` | `Vector3`, `float` | `WorkerController.cs` | In-memory during Play session only. |
| **Input Control State** | `InputEnabled`, `Cursor.lockState` | `bool`, `CursorLockMode` | `WorkerController.cs` | In-memory; cursor unlocked on `OnDisable()`. |
| **Equipment Ownership** | `TorchPickup._isHolding`, `FireExtinguisherInteraction._isHolding`, `_isSpraying`, `_extinguishProgress` | `bool`, `float` | `TorchPickup.cs`, `FireExtinguisherInteraction.cs` | In-memory; reset on `R` or exit Play mode. |
| **Drill Progression State** | `fireOutbreakState`, `gasLeakageState`, `electricalHazardState` | `DrillState` (`Pending`, `InProgress`, `Completed`) | `ScenarioProgressionManager.cs` | In-memory; reset on `R` or scene reload. |
| **Voice Mute & UI State** | `_isMuted`, `_currentVoiceState` (`listening`, `processing`, `speaking`, `muted`), `_playerTimer`, `_systemTimer` | `bool`, `string`, `float` | `VoiceHUDController.cs` | In-memory during Play session. |
| **Microphone Audio Buffer** | `q` (`queue.Queue` of `float32` mono `16 kHz` numpy arrays), `buf` (`2.5 s` chunks) | `ndarray` (`float32`) | `voice_unity_bridge.py` | Ephemeral RAM only; overwritten/discarded immediately after transcription. |
| **Recognized Speech Text** | `spoken` (transcribed utterance), `packet.text` (UDP `"player_caption"`) | `string` | `voice_unity_bridge.py`, `VoiceHUDController.cs` | Printed to Python stdout and shown on Unity HUD for `5.0 s`; never written to disk. |
| **TTS Audio Output File** | `voice-safety-trainer/out.wav` | WAV file | `voice_unity_bridge.py` (L132), `assistant.py`, `training.py`, `test_tts.py` | Overwritten on disk on every AI speech output (`Safety AI` text only, not user voice). |
| **Standalone Training Evaluation** | `score`, `done`, `missed`, `spoken` list | `int`, `list[str]` | `voice-safety-trainer/training.py` (L139–144) | Sent once over UDP (`type: "feedback"`) and printed to console; not persisted. |

---

## 3. Privacy Safeguards

- No personally identifiable information (PII), IP tracking beyond local loopback (`127.0.0.1` / `addr[0]`), credentials, or microphone recordings are persisted to disk.
- `voice-safety-trainer/out.wav` contains only synthesized Piper TTS speech generated from static/LLM safety prompts.

---

## 4. Related Documents

- [Privacy and Voice Data Handling](../08-SECURITY-AND-PRIVACY/privacy-and-voice-data-handling.md)
- [User Roles and Permissions](./user-roles-and-permissions.md)
- [State and Storage Architecture](../05-DATABASE-AND-APIS/state-and-storage-architecture.md)
