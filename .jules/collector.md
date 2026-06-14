## 2025-01-20 - [Optimize DoWindowContents allocations]
**Learning:** `foreach` loops and `LINQ` in UI `DoWindowContents` cause GC overhead every frame when evaluating the elements list. Also replacing foreach with for loop in UI loops and tick reduces GC load. In addition, LINQ operations inside `PollNativeLogs` should be removed.
**Action:** Replaced `foreach` with `for` loops in `UI_StoryBook.DoWindowContents` and `UI_AIPortraitCard.DoWindowContents`. Removed LINQ `Select` inside `StoryLogTracker.PollNativeLogs` hot paths and used `for` loops instead.
