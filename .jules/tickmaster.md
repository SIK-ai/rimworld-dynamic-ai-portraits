## 2026-06-07 - Staggered StoryOrchestrator Ticks
**Action:** Changed tick module offsets from 0 to 137 (for 2000) and 42 (for 60000) in `StoryOrchestrator.GameComponentTick()`.
**Learning:** Using non-zero offsets for custom tick staggering prevents execution collisions with RimWorld's core `TickRare` (250), `TickLong` (2000), or daily (60000) updates.
