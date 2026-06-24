## 2024-05-18 - Improve Gallery Hover State
**Observation:** The `DrawTile` method in `Dialog_PawnGallery` was using manual `Mouse.IsOver(tile)` checks to draw highlights and tooltips.
**Action:** Replaced `Mouse.IsOver` block with Ludeon's native `Widgets.DrawHighlightIfMouseover(tile)` and made `TooltipHandler.TipRegion` unconditional, as both natively handle hover state checking internally.
