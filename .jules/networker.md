## 2026-06-11 - Replace System.Random with UnityEngine.Random for pure visual effects

**Observation:** The `PromptCompiler` uses `System.Random` for purely visual, client-side generation logic.
**Action:** Replaced `System.Random` with `UnityEngine.Random.Range` to prevent potential desyncs and adhere to Multiplayer compatibility boundaries where `UnityEngine.Random` is used for purely visual effects, ensuring the game's core deterministic `Verse.Rand` is not affected inadvertently.
