## YYYY-MM-DD - Cache TicksGame Property Lookup
**Learning:** When a tick loop repeatedly accesses Find.TickManager.TicksGame for multiple modulo staggering checks, it should be assigned to a local variable to avoid redundant property evaluations within the same tick frame.
**Action:** Assigned Find.TickManager.TicksGame to a local variable `ticks` in StoryOrchestrator.GameComponentTick().
