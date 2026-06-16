## 2025-02-14 - Initialize Collections in ExposeData
**Action:** Added null checks and initialization for collections `activePortraits`, `pawnFraming`, `pawnVideoToggles`, `pawnExcludeHelmet`, `pawnGearRef`, and `pawnRefPortrait` within the `Scribe.mode == LoadSaveMode.PostLoadInit` block in `ModSettings.cs`.
**Learning:** In RimWorld, when Scribe loads collections that were saved as null or empty, they might remain uninitialized or null after the loading phase. It is crucial to initialize them in `PostLoadInit` to prevent NullReferenceExceptions during gameplay.
