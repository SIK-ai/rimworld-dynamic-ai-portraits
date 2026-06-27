## 2024-05-18 - Stagger heavy polling in StoryOrchestrator
**Observation:** Multiple heavy operations (`PollNativeLogs` and `PollExternalLogs`) were scheduled to run on the exact same tick interval (`Find.TickManager.TicksGame % 2000 == 0`), leading to simultaneous execution and potential lag spikes.
**Action:** Staggered `PollExternalLogs` to run at `Find.TickManager.TicksGame % 2000 == 1000` to distribute the CPU load more evenly across the tick loop.
