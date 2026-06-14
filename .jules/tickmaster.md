## 2026-06-14 - Tick optimization for StoryOrchestrator
**Learning:** GameComponent lacks `TickRare()` or `TickLong()`. Placing an early-return modulo check at the very beginning of `GameComponentTick()` prevents bypassing execution and saves CPU cycles.
**Action:** Added `if (Find.TickManager.TicksGame % 2000 != 0) return;` to the beginning of `GameComponentTick()` in `StoryOrchestrator.cs` and removed the redundant nested 2000-tick check.
