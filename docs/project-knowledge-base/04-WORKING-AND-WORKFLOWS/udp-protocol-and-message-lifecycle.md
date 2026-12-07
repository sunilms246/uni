# UDP Protocol and Message Lifecycle

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document the exact socket configuration, thread model, JSON schemas, and message sequences between Unity (`VoiceHUDController.cs`) and Python (`voice_unity_bridge.py` / `training.py`).

---

## 1. Socket & Threading Architecture

| Endpoint | Process | Bind / Target | Purpose |
|---|---|---|---|
| **Unity Listener** | `VoiceHUDController.cs` | Binds `UdpClient(5006)` (`listenPort = 5006`) on background daemon thread `ReceiveThreadLoop` | Receives JSON from Python, enqueues into `ConcurrentQueue<string>`, processes on main thread `Update()`. |
| **Unity Sender** | `VoiceHUDController.cs` | Sends via ephemeral `new UdpClient()` to `127.0.0.1:5005` (`pythonHost`, `sendPort`) | Transmits `ping`, `toggle_mute`, and `speak` commands to Python. |
| **Python Listener** | `voice_unity_bridge.py` | Binds `socket.bind(("0.0.0.0", 5005))` on daemon thread `listen_unity_commands()` | Receives Unity commands and updates `UNITY_IP = addr[0]` dynamically from sender IP. |
| **Python Sender** | `voice_unity_bridge.py` | `sock.sendto(..., (UNITY_IP, 5006))` | Transmits `player_caption`, `system_caption`, and `status` packets to Unity. |

---

## 2. Active Bridge Message Lifecycle (`voice_unity_bridge.py` ↔ `VoiceHUDController.cs`)

```mermaid
sequenceDiagram
    participant Unity as VoiceHUDController (UDP :5006)
    participant Py as voice_unity_bridge.py (UDP :5005)

    Unity->>Py: {"type": "ping"}
    Py->>Unity: {"type": "status", "state": "listening" | "muted"}

    Unity->>Py: {"type": "toggle_mute"}
    Py->>Unity: {"type": "status", "state": "muted" | "listening"}

    Unity->>Py: {"type": "speak", "text": "..."}
    Py->>Unity: {"type": "system_caption", "sender": "Safety AI", "text": "...", "timestamp": 1700000000.0}
    Py->>Unity: {"type": "status", "state": "speaking"}
    Note over Py: Piper generates out.wav & sounddevice plays audio
    Py->>Unity: {"type": "status", "state": "listening"}

    Note over Py: User speaks into microphone & matches EMERGENCY_RULES
    Py->>Unity: {"type": "player_caption", "sender": "You", "text": "...", "timestamp": 1700000001.0}
    Py->>Unity: {"type": "status", "state": "processing"}
    Py->>Unity: {"type": "system_caption", "sender": "Safety AI", "text": "...", "timestamp": 1700000001.5}
    Py->>Unity: {"type": "status", "state": "speaking"}
    Py->>Unity: {"type": "status", "state": "listening"}
```

---

## 3. Complete Packet Type Reference

### 3.1 Unity → Python (`127.0.0.1:5005`)

| `type` | Payload Fields | Triggered By | Python Handler |
|---|---|---|---|
| `"ping"` | `{"type": "ping"}` | `VoiceHUDController.Start()` | Replies with current `"listening"` or `"muted"` status. |
| `"toggle_mute"` | `{"type": "toggle_mute"}` | `VoiceHUDController.ToggleMute()` (`V` key) | Flips `is_muted`, replies with `"muted"` or `"listening"`. |
| `"speak"` | `{"type": "speak", "text": "<msg>"}` | `ScenarioProgressionManager`, `FireEmergencySystem`, `FireExtinguisherInteraction`, `GasLeakScenario`, `ElectricMCBBox` | Spawns daemon `speak_audio(text)` thread. |

### 3.2 Python → Unity (`UNITY_IP:5006`)

| `type` | Payload Fields | Unity `VoiceHUDController` Action |
|---|---|---|
| `"player_caption"` | `{"type": "player_caption", "sender": "You", "text": "<spoken>", "timestamp": <float>}` | Calls `ShowPlayerSubtitle(packet.text)` (Cyan `You: "..."`, `5.0 s` timer). |
| `"system_caption"` | `{"type": "system_caption", "sender": "Safety AI", "text": "<reply>", "timestamp": <float>}` | Calls `ShowSystemSubtitle(packet.text)` (Gold `Safety AI: ...`, `7.5 s` timer). |
| `"status"` | `{"type": "status", "state": "listening" \| "processing" \| "speaking" \| "muted"}` | Updates `_currentVoiceState`, `_isMuted`, and top-right `VoiceStatusText`. |

---

## 4. Legacy Protocol Note (`training.py`)

`voice-safety-trainer/training.py` uses an older, incompatible packet schema on the same ports (`5005`/`5006`):
- Expects inbound `{"type": "scenario", "name": "fire" | "welding"}`.
- Sends outbound `"scenario_started"`, `"transcript"`, `"feedback"`, and `"coach"` — **none** of which are handled by `VoiceHUDController.HandleIncomingPacket()`.

---

## 5. Source-Code References

- `Assets/Scripts/VoiceHUDController.cs` (L27–54, L137–237)
- `voice-safety-trainer/voice_unity_bridge.py` (L76–88, L114–177)
- `voice-safety-trainer/training.py` (L43–60, L112–151)

---

## 6. Related Documents

- [UDP API Overview](../05-DATABASE-AND-APIS/udp-api-overview.md)
- [Complete UDP and Script API Reference](../05-DATABASE-AND-APIS/complete-udp-and-script-api-reference.md)
- [Network and IPC Security](../08-SECURITY-AND-PRIVACY/network-and-ipc-security.md)
