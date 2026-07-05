## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## YYYY-MM-DD - Add Tooltips for Disabled Buttons
**Learning:** A button that is disabled (`GUI.enabled = false;`) doesn't explain to the user *why* it's disabled, leading to UX friction.
**Action:** Added `TooltipHandler.TipRegion` after the `Widgets.ButtonText` calls for "Save Text Sibling", "Generate Custom", and "Save to .txt" in `Source/ModSettings.cs` to show unconditional tooltips even when `GUI.enabled` is false.
