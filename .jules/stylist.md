## 2025-02-18 - Stylist UI Improvements
**Observation:** Hover states and tooltips for gallery tiles were manually guarded by `if (Mouse.IsOver(tile))`.
**Action:** Replaced conditional blocks with `Widgets.DrawHighlightIfMouseover(rect)` and unconditional `TooltipHandler.TipRegion` to simplify UI code and rely on internal hover checks.
**Learning:** RimWorld's UI functions often include built-in mouse intersection testing, removing the need for manual `Mouse.IsOver` wrappers.
