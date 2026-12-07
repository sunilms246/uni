# Secrets and Environment Security

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Verify how secrets, API keys, `.env` files, and local tool configurations are handled across `Mynew`.

---

## 1. Secrets & Credentials Audit

- **API Keys / Tokens / Passwords:** **None present.** Because all AI inference (`faster-whisper`, `piper-tts`, and optional `ollama`) runs locally, no OpenAI, HuggingFace, Gemini, AWS, or database credentials are required or stored anywhere in `Assets/`, `ProjectSettings/`, or `voice-safety-trainer/`.
- **`.env` Files:** None exist in the repository.

---

## 2. `.gitignore` Protection Rules

Both root `.gitignore` and `voice-safety-trainer/.gitignore` exclude local environment/model/tooling files from version control:
- **Root `.gitignore`:** Excludes `opencode.json`, `venv/`, `whisper-env/`, `voice-safety-trainer/venv/`, `voice-safety-trainer/voices/`, `voice-safety-trainer/*.wav`, `voice-safety-trainer/*.onnx`, `voice-safety-trainer/*.onnx.json`, `Assets/Screenshots/`, `Library/`, `UserSettings/`, `Logs/`, `/My project/`.
- **Note on Existing Tracked Artifacts:** `voice-safety-trainer/out.wav` and `opencode.json` were committed prior to or alongside `.gitignore` updates (`88998f7` / earlier commits), and `ProjectSettings/ProjectSettings.asset` contains a standard Unity `productGUID` (`205cee901b16b6246b9705a9d2b7446d`), which is a non-secret Unity project identifier.

---

## 3. Related Documents

- [Security Architecture](./security-architecture.md)
- [Environment & Configuration Reference](../12-REFERENCE-AND-APPENDICES/configuration-reference.md)
