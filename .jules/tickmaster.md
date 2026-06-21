## 2024-05-18 - StoryOrchestrator Tick Optimization
**Observation:** `StoryOrchestrator` uses `GameComponentTick()` and manual `Find.TickManager.TicksGame % X == 0` checks. While it checks once every 2000 and 60000 ticks respectively, `GameComponentTick` still runs every single tick just to perform those modulus operations, wasting CPU.
**Action:** Staggered the entire method's logic early to exit if `Find.TickManager.TicksGame % 2000 != 0` since all internal logic relies on multiples of 2000 ticks.
**Learning:** Early exits with modular arithmetic on game ticks can prevent multiple redundant conditional checks running every frame or tick loop cycle.
