## 2024-06-17 - [Tick optimization]
**Observation:** `StoryOrchestrator.cs` checks modulo 60000 every single tick in `GameComponentTick()`.
**Action:** Nested the 60000 modulus check inside the 2000 modulus block since 60k is a multiple of 2k, saving modulus calculations on the other 1999 ticks.
**Learning:** For heavy condition checks based on ticks, nest larger multiples inside smaller multiple blocks to reduce check frequency in hot paths.
