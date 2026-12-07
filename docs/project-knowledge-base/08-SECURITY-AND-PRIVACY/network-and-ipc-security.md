# Network and IPC Security

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Analyze the UDP socket bindings, JSON serialization/deserialization safety, and local MCP endpoint security in `Mynew`.

---

## 1. UDP Socket Bindings & Exposure

1. **Python Bridge (`voice_unity_bridge.py` L81 & `training.py` L45):**
   - Calls `sock.bind(("0.0.0.0", 5005))`, binding on **all network interfaces** rather than `"127.0.0.1"`.
   - Dynamically trusts sender IP: `UNITY_IP = addr[0]` (`voice_unity_bridge.py` L161).
   - **Risk:** If host firewall allows UDP `5005` on a shared LAN, another host on the subnet could send `{"type": "speak", "text": "..."}` to trigger local TTS playback and redirect `UNITY_IP` to itself.
2. **Unity HUD (`VoiceHUDController.cs` L141 & L185):**
   - Calls `new UdpClient(5006)`, which also binds on `0.0.0.0:5006` (IPv4 Any).
   - Outbound sends target `pythonHost = "127.0.0.1"` on port `5005`.
   - **Risk:** Any local process or LAN peer able to reach UDP `5006` could inject `player_caption`, `system_caption`, or `status` packets into the HUD.

---

## 2. JSON Handling & Injection Considerations

- **Unity `SendToPython` (`ScenarioProgressionManager.cs` L283):**
  - Builds JSON via string concatenation: `"{\"type\": \"speak\", \"text\": \"" + message.Replace("\"", "\\\"") + "\"}"`.
  - Safe for current hardcoded strings, but unsafe if untrusted strings containing `\n`, `\r`, or `\` are ever passed.
- **Unity `HandleIncomingPacket` (`VoiceHUDController.cs` L211):**
  - Uses `UnityEngine.JsonUtility.FromJson<VoicePacket>(json)` inside `try/catch`.
  - Safe against code execution, though `packet.text` is interpolated into uGUI `Text` with `supportRichText = true` (RichText tags like `<color>`/`<size>` in incoming `text` are rendered visually).
- **Python `speak_audio` (`voice_unity_bridge.py` L131–134):**
  - Passes text via `stdin` (`input=text.encode("utf-8")`) to `subprocess.run([sys.executable, "-m", "piper", ...])` with `shell=False` (list arguments) — **safe against OS shell command injection**.

---

## 3. Development Tooling Endpoint (`opencode.json`)

- `opencode.json` (gitignored) configures `"unityMCP"` at `"http://127.0.0.1:8080/mcp"` for local Editor MCP usage. Not compiled into or used by the runtime Unity build.

---

## 4. Related Documents

- [Security Architecture](./security-architecture.md)
- [Security Limitations](./security-limitations.md)
- [UDP Protocol and Message Lifecycle](../04-WORKING-AND-WORKFLOWS/udp-protocol-and-message-lifecycle.md)
