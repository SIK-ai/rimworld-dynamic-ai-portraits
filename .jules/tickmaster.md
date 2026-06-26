
## YYYY-MM-DD - Stagger logic in StoryOrchestrator.cs
**Optimization:** Staggered the 2000 tick log polling in StoryOrchestrator.cs to execute at `TicksGame % 2000 == 1000`.
**Learning:** This prevents the 2000-tick polling from occurring on the exact same tick as the 60000-tick story generation check, minimizing lag spikes.
