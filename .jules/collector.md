## 2024-05-18 - StoryLogTracker GC Optimization

**Observation:** `StoryLogTracker.cs` was using LINQ `Select` and instantiating new `HashSet` collections every 2000 ticks in `PollNativeLogs()`. In `PollExternalLogs()`, `File.ReadAllLines` was being used, allocating an array of strings for the entire file.

**Action:**
1. Replaced `foreach` loops with `for` loops in `InitializeIfNecessary` and `PollNativeLogs`.
2. Cached the `HashSet` instances (`currentBattleEntries` and `currentTaleIds`) at the class level and used `.Clear()` instead of instantiating new collections every polling cycle.
3. Removed `System.Linq` usage.
4. Replaced `File.ReadAllLines` with a memory-efficient `StreamReader.ReadLine` loop in `PollExternalLogs`.

**Result:** Significantly reduced GC allocations and memory churn in a method called regularly in the GameComponentTick.
