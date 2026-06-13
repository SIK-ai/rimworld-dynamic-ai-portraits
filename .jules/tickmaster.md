## 2026-06-13 - Tick optimization
**Learning:** GameComponent tick loops can be expensive even with inner modulo blocks if settings checks or modulo operations execute every tick.
**Action:** Move early-exit modulo checks to the very top of `GameComponentTick()` to bypass all execution completely.
