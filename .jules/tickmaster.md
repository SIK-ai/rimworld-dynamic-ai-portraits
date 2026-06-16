## 2026-06-16 - GameComponentTick Optimization
**Learning:** GameComponent doesn't have TickRare() or TickLong(). If a component only needs to run logic periodically (e.g., every 2000 ticks or 60000 ticks), putting an early return modulo check at the very beginning of GameComponentTick() bypasses execution entirely and saves CPU cycles compared to wrapping individual inner statements.
**Action:** Added `if (Find.TickManager.TicksGame % 2000 != 0) return;` to the start of StoryOrchestrator.GameComponentTick() and removed redundant internal checks.
