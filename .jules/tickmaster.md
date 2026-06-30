## 2024-05-18 - StoryOrchestrator Tick Optimization
**Learning:** Checking mod settings and polling conditions every single tick in `GameComponentTick` adds unnecessary CPU overhead, especially when the logic is only meant to execute every 2000 or 60000 ticks.
**Action:** Staggered the entire `GameComponentTick` method to early return if `TicksGame % 2000 != 0`, saving 1999/2000 executions of the method's conditionals.
