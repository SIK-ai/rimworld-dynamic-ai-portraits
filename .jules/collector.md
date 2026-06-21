## 2024-06-25 - StoryLogTracker PollNativeLogs optimization
**Observation:** `StoryLogTracker.PollNativeLogs` used nested `foreach` loops on `Find.PlayLog.AllEntries`, `Find.BattleLog.Battles` and `Find.TaleManager.AllTalesListForReading` to check existing logs, along with LINQ `Select` on tales. This allocates GC chunks every 2000 ticks.
**Action:** Replaced LINQ and `foreach` loops with `for` loops where possible to reduce memory churn. Replaced `var currentTaleIds = new HashSet<int>(...Select(t => t.id))` with a manually constructed `HashSet` built in a `for` loop.
**Learning:** Checking game log managers inside `Tick` methods requires extreme care to avoid creating hidden garbage through structural enumerators and LINQ operators.
