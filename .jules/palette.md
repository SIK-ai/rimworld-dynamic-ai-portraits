## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## 2024-06-26 - Missing Tooltips for Invisible Buttons
**Learning:** Widgets.ButtonInvisible does not automatically provide interaction cues. Interactive rows in custom menus and image tiles need tooltips or hover states so users know they can be clicked.
**Action:** When implementing Widgets.ButtonInvisible, always pair it with TooltipHandler.TipRegion and Mouse.IsOver highlighting to provide visual feedback and clear purpose.
