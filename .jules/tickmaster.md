## 2026-06-18 - Nest large tick modulo checks
**Observation:** When staggering tick logic inside a GameComponent, using multiple independent modulo checks (e.g. `% 2000` and `% 60000`) causes the larger check to evaluate to false almost every tick.
**Action:** Since 60000 is a multiple of 2000, I nested the `% 60000` check inside the `% 2000` block so it only evaluates when the 2000-tick interval hits.
**Learning:** Nest modulo checks of common factors to prevent evaluating the larger modulo on every game tick.
