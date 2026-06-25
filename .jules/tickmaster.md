## 2024-06-25 - Story Log Throttling
**Observation:** `StoryOrchestrator.GameComponentTick()` was executing `StoryLogTracker.PollNativeLogs()` and `StoryLogTracker.PollExternalLogs()` on the exact same tick (`% 2000 == 0`). `PollExternalLogs` contains heavy file I/O operations (`File.ReadAllLines`).
**Action:** Staggered `PollExternalLogs()` to execute at `Find.TickManager.TicksGame % 2000 == 1000` instead, splitting the processing overhead across two different ticks 1000 ticks apart to prevent a large combined lag spike every 2000 ticks.
