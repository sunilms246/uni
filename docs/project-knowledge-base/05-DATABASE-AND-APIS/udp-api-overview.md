# UDP API Overview

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Provide a high-level overview of the local UDP JSON API connecting Unity and Python, clarifying the absence of HTTP REST endpoints.

---

## 1. HTTP/REST API Status

- **HTTP / REST / GraphQL Endpoints:** `NOT APPLICABLE` — `Mynew` exposes **no** HTTP server or REST API for application functionality.
- *(Dev-only exception: `opencode.json` references `http://127.0.0.1:8080/mcp` for CoplayDev Unity MCP editor tooling.)*

---

## 2. Active Local UDP JSON API

All runtime inter-process communication uses **UTF-8 encoded JSON datagrams over IPv4 UDP** on localhost (`127.0.0.1`):

| Channel | Source → Destination | Transport | Purpose |
|---|---|---|---|
| **Command Channel** | Unity (`VoiceHUDController`) → Python (`voice_unity_bridge.py`) | UDP `127.0.0.1:5005` | Handshake (`ping`), mic mute toggle (`toggle_mute`), TTS speech synthesis (`speak`). |
| **Telemetry & Caption Channel** | Python (`voice_unity_bridge.py`) → Unity (`VoiceHUDController`) | UDP `UNITY_IP:5006` | Live player speech subtitles (`player_caption`), AI subtitles (`system_caption`), mic/bridge state (`status`). |

---

## 3. Design Characteristics

- **Connectionless & Non-Blocking:** Unity sends UDP datagrams synchronously via short-lived `UdpClient` instances (`using (var sender = new UdpClient())`) and receives via a dedicated background `Thread` + `ConcurrentQueue<string>`.
- **Dynamic Return Address:** `voice_unity_bridge.py` starts with `UNITY_IP = "127.0.0.1"`, and updates `UNITY_IP = addr[0]` whenever a packet arrives on port `5005`.
- **No Authentication or Encryption:** Intended strictly for single-machine localhost loopback.

---

## 4. Related Documents

- [Complete UDP and Script API Reference](./complete-udp-and-script-api-reference.md)
- [UDP Protocol and Message Lifecycle](../04-WORKING-AND-WORKFLOWS/udp-protocol-and-message-lifecycle.md)
- [Network and IPC Security](../08-SECURITY-AND-PRIVACY/network-and-ipc-security.md)
