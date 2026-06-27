## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## YYYY-MM-DD - Disabled Button Tooltips
**Learning:** Setting `GUI.enabled = false` without providing feedback leaves users confused about why they cannot interact with a button, especially for state-dependent actions like saving or when a background process is running.
**Action:** Always provide a `TooltipHandler.TipRegion(rect, "...")` immediately following a disabled state to explain the condition to the user, ensuring the interface remains intuitive and accessible.
