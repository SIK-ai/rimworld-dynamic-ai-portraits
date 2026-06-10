## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## 2026-06-10 - Add tooltips to disabled buttons
**Learning:** RimWorld's IMGUI allows `TooltipHandler.TipRegion` to be called on a rect even when `GUI.enabled = false`. This provides crucial UX feedback explaining *why* an action is unavailable, which is especially important for buttons reliant on contextual selection (like needing to select a portrait first).
**Action:** When setting `GUI.enabled = false` to disable a button, always pair it with a `TooltipHandler.TipRegion` call on the button's `Rect` so the user is guided on how to enable the action.
