## 2024-05-14 - [Remove GC spikes in StoryLogTracker]
**Learning:** LINQ calls like `.Select()` and new `HashSet` allocations inside tick-polled logic (`PollNativeLogs`) cause frequent GC allocations and potential micro-stutters.
**Action:** Replaced `foreach` loops and `.Select()` calls with `for` loops in `PollNativeLogs`. Cached `HashSet` collections as static fields to reuse them instead of re-allocating them on every poll.
