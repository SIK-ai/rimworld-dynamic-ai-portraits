## YYYY-MM-DD - GC Allocation in Story Engine
**Learning:** LINQ (`.Select`) and `new HashSet` allocations in hot paths like `StoryLogTracker.PollNativeLogs` (which is ticked periodically) can cause regular GC pressure. Similarly, `foreach` loops over lists in `OnGUI` (like `UI_StoryBook.DoWindowContents`) allocate enumerators every frame, causing memory churn.
**Action:** Replaced `var hashSet = new HashSet...` with cached static `HashSet`s and `.Clear()` calls. Replaced LINQ `.Select` with a simple `for` loop. Replaced `foreach` loops in `DoWindowContents` with `for (int i = 0...` loops.
