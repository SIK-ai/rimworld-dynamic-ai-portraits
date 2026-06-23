## 2024-05-24 - Optimize GameComponentTick
**Observation:** `StoryOrchestrator.GameComponentTick()` runs every tick and checks modular conditions.
**Action:** Hoisted the modular check (`Find.TickManager.TicksGame % 2000 != 0`) into an early exit guard clause to prevent evaluating subsequent conditions on non-target ticks.
**Learning:** `GameComponent` lacks native `TickRare()` or `TickLong()` overrides. To optimize `GameComponentTick()`, manually stagger execution and hoist the modular check into an early exit guard clause.
