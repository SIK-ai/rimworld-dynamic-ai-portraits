## YYYY-MM-DD - Unconditional Tooltips and Hover Highlights
**Learning:** TooltipHandler.TipRegion manages mouse-over logic internally and must be called unconditionally during UI drawing.
**Action:** Replaced a manual if (Mouse.IsOver(rect)) { Widgets.DrawHighlight(rect); } block with Widgets.DrawHighlightIfMouseover(rect) and removed the condition around TooltipHandler.TipRegion.
