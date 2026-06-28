## YYYY-MM-DD - [Tick optimization] Stagger Story Engine Generation
**Observation:** In `StoryOrchestrator.cs`, both `PollNativeLogs()` and `GenerateStory()` checks occur simultaneously on 60,000 tick multiples, since 60,000 is divisible by 2,000.
**Action:** Changed the 60,000 tick check for `GenerateStory()` to use `Find.TickManager.TicksGame % 60000 == 1000` so that it fires half-way between the 2,000 tick log polling cycles.
