## 2026-06-03 - Tick Staggering Optimization
**Action:** Offset StoryOrchestrator tick calculations from 0 to prime numbers (17 and 19).
**Learning:** Using an offset of 0 aligns precisely when RimWorld processes core engine `TickRare` or `TickLong` batches, leading to CPU spikes. Using arbitrary prime number offsets distributes the calculation to idle frames.
