# Security Architecture

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Summarize the security posture, trust boundaries, local attack surface, and non-applicable security mechanisms in `Mynew`.

---

## 1. Security Posture Overview

`Mynew` is a **single-user, offline, local workstation simulator**. It does not expose public web services, store user credentials, process financial data, or upload telemetry to external servers.

| Security Domain | Status | Evidence / Notes |
|---|---|---|
| **Authentication & Sessions** | `NOT APPLICABLE` | No user accounts, login, JWTs, or session tokens. |
| **Authorization / RBAC** | `NOT APPLICABLE` (Runtime) | Only separation is Unity `#if UNITY_EDITOR` stripping editor click cheats (`EmergencyButtonPress.HandleEditorClick`) from player builds. |
| **Network Transport** | `VERIFIED` (Local Loopback UDP) | Unity binds `:5006` (`UdpClient(listenPort)`); Python binds `0.0.0.0:5005`. No TLS/DTLS or HMAC authentication. |
| **File Upload / External Storage** | `NOT APPLICABLE` | No user file upload endpoints; only `out.wav` is written by Piper TTS in `voice-safety-trainer/`. |
| **Data Privacy (Voice/Audio)** | `VERIFIED` (Local RAM Only) | Mic audio is processed locally in RAM by `faster-whisper` and discarded. |

---

## 2. Trust Boundaries

```mermaid
flowchart LR
    LocalHost["Single Windows Workstation"]
    subgraph Trusted["Trusted Local Processes"]
        Unity["Unity 6 Client\n(UDP 5006)"]
        Py["voice_unity_bridge.py\n(UDP 5005)"]
    end
    subgraph UntrustedNet["Local LAN / External Interfaces (Exposed if Firewall Open)"]
        AnyNIC["0.0.0.0:5005 & *:5006\nUnauthenticated UDP Sockets"]
    end

    Unity <--> Py
    AnyNIC -.->|"If Windows Firewall permits"| Unity & Py
```

---

## 3. Related Documents

- [Network and IPC Security](./network-and-ipc-security.md)
- [Privacy and Voice Data Handling](./privacy-and-voice-data-handling.md)
- [Security Limitations](./security-limitations.md)
