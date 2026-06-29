## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## YYYY-MM-DD - Replace manual hover highlight with idiomatic method
**Learning:** In RimWorld UI development, manual hover checks like `if (Mouse.IsOver(rect)) { Widgets.DrawHighlight(rect); }` should be replaced with the idiomatic `Widgets.DrawHighlightIfMouseover(rect)` for consistency and correct hover state management. Furthermore, tooltips (`TooltipHandler.TipRegion`) should be unconditional and registered every frame rather than nested inside hover checks to prevent flickering.
**Action:** Always prefer `Widgets.DrawHighlightIfMouseover(rect)` over manual hover/highlight patterns.
