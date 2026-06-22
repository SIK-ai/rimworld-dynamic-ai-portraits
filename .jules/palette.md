## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2026-06-22 - Add tooltips to disabled buttons
**Learning:** Users can be confused when buttons are disabled without context. Adding `TooltipHandler.TipRegion` alongside `GUI.enabled = false` improves accessibility and clarity.
**Action:** Always provide a tooltip explaining why an interactive element is disabled.
