## YYYY-MM-DD - Unconditional Tooltips & Idiomatic Hover Highlights
**Learning:** Tooltips must be unconditionally registered via `TooltipHandler.TipRegion` to function correctly and natively, avoiding `Mouse.IsOver` wrappers. Idiomatic hover states should use `Widgets.DrawHighlightIfMouseover(rect)`.
**Action:** Updated `UI_AIPortraitCard.cs`'s gallery tiles to use unconditional tooltips and `Widgets.DrawHighlightIfMouseover`.
