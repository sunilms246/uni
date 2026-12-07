# Security Limitations

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document verified security gaps and hardening opportunities without modifying existing code.

---

## 1. Verified Security Limitations

| ID | Limitation | Location | Technical Impact |
|---|---|---|---|
| **SEC-01** | **Wildcard UDP Bind (`0.0.0.0:5005` & `*:5006`)** | `voice_unity_bridge.py` (L81), `training.py` (L45), `VoiceHUDController.cs` (L141) | Listens on all host interfaces instead of `127.0.0.1` loopback, exposing UDP ports if host firewall permits inbound LAN traffic. |
| **SEC-02** | **Dynamic Unauthenticated Peer Hijack (`UNITY_IP = addr[0]`)** | `voice_unity_bridge.py` (L161) | Any sender reaching UDP `5005` redirects subsequent `player_caption`, `system_caption`, and `status` packets to its own IP. |
| **SEC-03** | **Unauthenticated `speak` Command & Missing Lock** | `voice_unity_bridge.py` (L171–174) | Any process sending `{"type": "speak", "text": "..."}` to port `5005` triggers Piper TTS audio output and overwrites `out.wav`. |
| **SEC-04** | **uGUI RichText Injection Surface** | `VoiceHUDController.cs` (L248, L257, L371, L397) | `supportRichText = true` renders `<color>`, `<size>`, `<b>` tags if present in UDP `text` payloads. |
| **SEC-05** | **Manual JSON String Escaping** | `ScenarioProgressionManager.cs` (L283) | Escapes `"` only (`Replace("\"", "\\\"")`), not `\`, `\n`, or `\r`. |
| **SEC-06** | **No Built-In Access Control** | Project-wide | Any user at the workstation can press `R` (reset), `G` (gas leak test), or `V` (mute) without instructor authentication. |

---

## 2. Related Documents

- [Network and IPC Security](./network-and-ipc-security.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
- [Future Enhancements and Roadmap](../11-MAINTENANCE-AND-OPERATIONS/future-enhancements-and-roadmap.md)
