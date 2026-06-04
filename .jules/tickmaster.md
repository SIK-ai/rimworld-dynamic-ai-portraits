## 2026-06-01 - Tick Staggering in StoryOrchestrator
**Action:** Changed Find.TickManager.TicksGame % X == 0 checks to Find.TickManager.TicksGame % X == Y with custom staggered offsets (113 and 427).
**Learning:** Using `TicksGame % X == 0` causes execution precisely when RimWorld processes core engine TickRare/TickLong batches. Offsetting the modulo check by an arbitrary number distributes the calculation to frames where the CPU is idle.
