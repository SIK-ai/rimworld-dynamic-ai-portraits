## 2026-06-06 - Stagger Story Engine Ticks
**Action:** Changed StoryOrchestrator.cs tick checks from `% 2000 == 0` and `% 60000 == 0` to `% 2000 == 137` and `% 60000 == 42`.
**Learning:** Staggering custom intervals with non-zero offsets prevents collisions with the game's core TickLong updates, distributing the CPU load.
