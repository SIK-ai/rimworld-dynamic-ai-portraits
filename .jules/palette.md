## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2025-02-23 - Explaining Disabled UI States
**Learning:** RimWorld GUI buttons disabled with `GUI.enabled = false` can leave users confused about why they cannot click them.
**Action:** When setting `GUI.enabled = false`, always provide a `TooltipHandler.TipRegion(rect, "reason")` on the same button rectangle to explain the disabled state.
