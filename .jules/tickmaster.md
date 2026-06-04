## 2026-06-04 - Stagger Tick Offsets
**Action:** Offset StoryOrchestrator tick calculations by prime numbers (17 and 37) instead of 0.
**Learning:** Using 0 for custom tick staggering offsets aligns with RimWorld's core TickRare/TickLong batches and causes CPU spikes. Using prime offsets distributes computations to idle frames.
