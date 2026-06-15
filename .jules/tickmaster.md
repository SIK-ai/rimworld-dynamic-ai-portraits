## 2026-06-15 - Optimize StoryOrchestrator Tick
**Learning:** GameComponent lacks TickRare/TickLong. Applying an early return modulo check at the beginning of GameComponentTick() saves CPU cycles bypassing the method execution.
**Action:** Added `if (Find.TickManager.TicksGame % 2000 != 0) return;` to `StoryOrchestrator.GameComponentTick()` and simplified the inner modulo logic.
