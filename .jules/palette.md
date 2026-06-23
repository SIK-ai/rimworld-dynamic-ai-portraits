## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## 2024-06-23 - Add tooltips for disabled buttons
**Learning:** Setting GUI.enabled = false disables interactive elements, but without an explanation, users might not know why the button is disabled. It's important to provide a TooltipHandler.TipRegion to explain the reason.
**Action:** Always pair GUI.enabled = false with TooltipHandler.TipRegion on the same UI rect to ensure users understand the disabled state.
