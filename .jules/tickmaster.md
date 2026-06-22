## 2026-06-22 - StoryOrchestrator Tick Optimization
**Observation:** `StoryOrchestrator.GameComponentTick` evaluates mod settings and performs multiple modulo checks every single tick.
**Action:** Hoisted `Find.TickManager.TicksGame % 2000 != 0` as an early exit guard clause to prevent evaluating conditions on non-target ticks, since the only other logic runs every 60000 ticks (which is divisible by 2000).
**Learning:** In `GameComponentTick()`, staggering execution with an early exit guard saves CPU cycles over putting the modulo checks inside the tick method.
