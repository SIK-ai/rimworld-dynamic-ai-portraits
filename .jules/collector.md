## 2024-05-24 - Reduce GC in StoryEngine's PollNativeLogs

**Observation:** StoryLogTracker.PollNativeLogs and StoryLogTracker.PollExternalLogs are called every 2000 ticks. PollNativeLogs executes LINQ Select and HashSet.IntersectWith which create garbage repeatedly. IntersectWith allocates internal buckets each time.

**Action:** Replace `IntersectWith` with manual loops using `RemoveWhere` or similar, removing the `Select` completely.

**Learning:** `IntersectWith` has high GC impact as it re-allocates under the hood when working with large or dynamic collections. LINQ `Select` creates a new `IEnumerable` every call.
