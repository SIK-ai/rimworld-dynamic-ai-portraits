## 2024-05-01 - Hoisting Tick Modular Checks
**Learning:** GameComponent lacks native TickRare() or TickLong() overrides. Checking modulo conditions sequentially on every tick is inefficient.
**Action:** Manually stagger execution by hoisting the modular check into an early exit guard clause to prevent evaluating subsequent conditions on non-target ticks.

## 2024-05-01 - Optimizing File Reading in Hot Paths
**Learning:** `File.ReadAllLines` allocates a massive string array, leading to high GC overhead when reading files in a polled method.
**Action:** Replaced `File.ReadAllLines` with a `StreamReader` wrapped in a `using` block to read sequentially and avoid unnecessary memory allocations.
