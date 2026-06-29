## YYYY-MM-DD - Gallery Tooltips & Hover
**Learning:** TooltipHandler.TipRegion registers a tooltip region and handles mouse-over logic internally. It must be called unconditionally every frame during UI drawing, not conditionally nested inside an if (Mouse.IsOver(rect)) block. Manual hover highlighting like if (Mouse.IsOver(rect)) { Widgets.DrawHighlight(rect); } can be simplified to the idiomatic Widgets.DrawHighlightIfMouseover(rect).
**Action:** Updated DrawTile in UI_AIPortraitCard.cs to register TooltipHandler.TipRegion unconditionally and use Widgets.DrawHighlightIfMouseover.
