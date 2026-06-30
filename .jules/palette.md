## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2024-06-30 - Tooltip Regions and Mouse.IsOver Warning
**Learning:** In RimWorld UI development, `TooltipHandler.TipRegion(rect, text)` registers a tooltip region and handles mouse-over logic internally. It must be called unconditionally every frame during UI drawing, not conditionally nested inside an `if (Mouse.IsOver(rect))` block.
**Action:** Always place `TooltipHandler.TipRegion` outside of `if (Mouse.IsOver)` blocks.
