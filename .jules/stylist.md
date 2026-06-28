## YYYY-MM-DD - [Unconditional Tooltips and DrawHighlightIfMouseover]
**Learning:** TooltipHandler.TipRegion registers a tooltip region and handles mouse-over logic internally. It must be called unconditionally every frame during UI drawing, not conditionally nested inside an if (Mouse.IsOver(rect)) block. Additionally, Widgets.DrawHighlightIfMouseover is the idiomatic way to handle simple hover highlights.
**Action:** Unnested TooltipHandler.TipRegion from Mouse.IsOver check in UI_AIPortraitCard.cs and replaced manual hover highlight with Widgets.DrawHighlightIfMouseover.
