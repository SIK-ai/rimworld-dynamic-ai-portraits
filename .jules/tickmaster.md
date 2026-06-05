## 2024-05-20 - [Explicit description of tick optimization]
**Action:** Staggered TicksGame % 2000 to 2011 and % 60000 to 13 in StoryOrchestrator to avoid CPU spikes.
**Learning:** Using 0 for the offset Y causes the execution to align precisely when RimWorld processes core engine TickRare or TickLong batches, leading to CPU spikes.
