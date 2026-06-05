## 2026-06-05 - StoryLogTracker PollNativeLogs Allocation Reduction
**Action:** Replaced inline HashSet instantiations and LINQ .Select() calls with static class-level scratchpads (scratchBattleEntries, scratchTaleIds) in PollNativeLogs. Converted all foreach loops over game logs to for loops.
**Learning:** Found significant allocation sources during periodic (~2000 tick) story polling. LINQ and new HashSet allocations inside PollNativeLogs were creating unnecessary GC churn. Moving to static cached sets and for loops prevents frame stutter during background event tracking.
