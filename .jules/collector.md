
## 2026-06-02 - Remove `new HashSet` and `.Select()` in `StoryLogTracker.cs`
**Action:** Replaced LINQ `.Select(t => t.id)` and `new HashSet` creations in `PollNativeLogs` with class-level cached `HashSet` objects (`scratchBattleEntries` and `scratchTaleIds`). Also replaced `foreach` loops with `for` loops across `StoryLogTracker`.
**Learning:** `StoryOrchestrator` called `PollNativeLogs` every 2000 ticks. The LINQ and new HashSet creations caused unnecessary GC allocations during the game tick.
