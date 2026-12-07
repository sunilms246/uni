# Model Evaluation and Limitations

**Implementation Status:** `VERIFIED` (documented from code inspection; no empirical accuracy benchmarks or datasets exist in the repository)  
**Document Purpose:** Document the absence of custom training datasets/evaluations and list verified technical limitations of the AI/ML and voice pipeline.

---

## 1. Training Dataset & Evaluation Status

- **Custom Training Datasets:** `NOT APPLICABLE` — `Mynew` does **not** train or fine-tune any ML models. All models (`faster-whisper` `tiny.en`, `piper-tts` `en_US-lessac-medium`, and optional `ollama` `llama3.2:1b`) are consumed as pre-trained weights.
- **Model Accuracy / Latency Benchmarks:** `UNKNOWN` — No evaluation scripts, WER benchmarks, confusion matrices, or latency logs exist in the repository. No performance numbers are claimed or fabricated.

---

## 2. Verified Technical Limitations

1. **First-Match Priority Ordering (`voice_unity_bridge.py`):**
   - `find_safety_guidance()` iterates `EMERGENCY_RULES` sequentially and returns on the first match. If a trainee says *"There is a fire near the electrical panel"*, only Rule 1 (`Fire`) triggers, ignoring `electrical` / `panel`.
2. **Substring False Positives:**
   - Because `voice_unity_bridge.py` uses `kw in text_lower` (substring check rather than word boundaries), short keywords such as `"run"` (Rule 7) or `"call"` (Rule 8) or `"gas"` (Rule 5) can match inside unrelated words (e.g., `"running"`, `"recall"`, `"gasp"`).
3. **Fixed 2.5-Second Chunking Boundary:**
   - `CHUNK_SEC = 2.5` slices audio strictly every `2.5 s` regardless of whether a user is mid-sentence, which can split a multi-word query across two separate transcriptions.
4. **English-Only Tiny Model:**
   - `WhisperModel("tiny.en", ...)` supports English only and trades recognition accuracy on strong accents or loud background alarms for CPU speed.
5. **No Speaker/AI Overlap Guard on Concurrent `speak` Commands:**
   - Each UDP `speak` command spawns a new thread calling `piper` writing to the same fixed `"out.wav"` path without a `threading.Lock`, which could cause file contention if Unity sends two `speak` packets nearly simultaneously.
6. **Scene Layout Mismatch in Rule 7 Text:**
   - Rule 7 states *"Follow the green emergency exit signs to the West door"*, whereas in `SampleScene.unity` the `FireExitDoor_Panel` is located on the North wall (`Z = 3.96`) and the `FireExtinguisher` / `EmergencyButton` are on `Wall_West` (`X = -5.91 / -5.98`).
7. **No Context Awareness of Active Unity Drill:**
   - `voice_unity_bridge.py` receives `speak` commands from Unity, but does not track which drill (`Scenario 1/2/3`) is currently `InProgress` when answering trainee questions.

---

## 3. Related Documents

- [Safety Knowledge Base and Intent Matching](./safety-knowledge-base-and-intent-matching.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
- [Future Enhancements and Roadmap](../11-MAINTENANCE-AND-OPERATIONS/future-enhancements-and-roadmap.md)
