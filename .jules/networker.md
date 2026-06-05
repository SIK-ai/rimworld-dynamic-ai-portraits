## 2024-05-20 - [Determinism/MP fix]
**Action:** Audited RNG usage.
**Learning:** Prompt generation uses System.Random, which is safe since it doesn't affect gameplay state.
