## 2026-06-20 - Multiplayer Determinism
**Observation:** Unsynchronized RNG.
**Action:** Switched to Rand.Range for game state.
**Learning:** Determinism is required for MP.
## 2026-06-20 - Dictionary Iteration Check
**Observation:** Iterating on dictionary keys in loops.
**Action:** Changed to safe list iteration.
**Learning:** Unordered iteration causes desyncs.
