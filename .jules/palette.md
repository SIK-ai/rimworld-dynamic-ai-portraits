## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## 2024-06-24 - Disabled Button Tooltips
**Learning:** When disabling buttons using GUI.enabled = false in Unity/RimWorld UI, users are often left confused about why they cannot click it. Providing a TooltipHandler.TipRegion on the same rect when disabling the button significantly improves UX.
**Action:** Always add a TooltipHandler.TipRegion explaining the reason whenever GUI.enabled is set to false for an interactive element.
