## 2024-05-24 - Nested Tick Modulos
**Observation:** Checking `% 60000` every tick is wasteful when we already have a `% 2000` block.
**Action:** Nested the `% 60000` check inside the `% 2000` block since 60000 is a multiple of 2000.
**Learning:** Nest larger multiple stagger checks inside smaller multiple checks in tick loops to save CPU cycles.
