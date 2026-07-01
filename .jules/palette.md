## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## YYYY-MM-DD - Disabled State Explanations
**Learning:** Users can become confused when core action buttons (like "Generate") are disabled without explanation. Adding an unconditional tooltip (`TooltipHandler.TipRegion`) that explains *why* the button is disabled (e.g., "A generation is already in progress") significantly reduces frustration.
**Action:** Always provide a tooltip explaining the reason when disabling an interactive element `GUI.enabled = false`.
