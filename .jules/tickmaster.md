## 2026-06-09 - Tick Optimization in StoryOrchestrator
**Action:** Staggered logic in GameComponentTick by adding non-zero offsets (42, 137) to Find.TickManager.TicksGame modulo checks.
**Learning:** RimWorld core updates often happen when the modulo is 0 (TickRare is 250, TickLong is 2000). Adding non-zero offsets prevents execution collisions and CPU spikes on the same frame.
