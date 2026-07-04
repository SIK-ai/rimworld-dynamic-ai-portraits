## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## YYYY-MM-DD - Native Tooltip Delay Handling
**Learning:** Wrapping `TooltipHandler.TipRegion` inside a `Mouse.IsOver` check breaks the game's native tooltip hover delay handling, causing tooltips to appear erratically or bypass user settings.
**Action:** Always call `TooltipHandler.TipRegion` unconditionally every frame for UI elements. The handler internally tracks mouse position and manages its own hover delays correctly.
