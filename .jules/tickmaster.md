## YYYY-MM-DD - Cache Find.TickManager.TicksGame in StoryOrchestrator
**Observation:** `StoryOrchestrator.GameComponentTick` was polling `Find.TickManager.TicksGame` multiple times per tick.
**Action:** Cached the tick value in a local variable `ticks` before performing the modulo checks. This avoids multiple property lookups per frame, reducing overhead.
