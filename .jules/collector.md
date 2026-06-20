## 2026-06-20 - GC Optimization in Tick
**Observation:** LINQ allocations inside Tick().
**Action:** Replaced LINQ with for loops.
**Learning:** GC spikes cause micro-stutters.
## 2026-06-20 - GUI Array Allocations
**Observation:** Array allocations in GUI.
**Action:** Cached GUI arrays.
**Learning:** The UI runs every frame; avoid allocations.
