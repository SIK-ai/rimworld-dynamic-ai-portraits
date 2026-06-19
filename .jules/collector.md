## 2026-06-19 - [GC Allocation Reduction in StoryLogTracker]
**Observation:** Found LINQ allocations and new HashSet allocations inside PollNativeLogs.
**Action:** Replaced LINQ and new allocations with cached HashSets and removed System.Linq.
**Learning:** GC spikes can cause micro-stutters. Avoid allocations in tick loops.
