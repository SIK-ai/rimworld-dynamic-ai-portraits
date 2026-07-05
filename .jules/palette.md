## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## YYYY-MM-DD - Add tooltips to disabled state buttons
**Learning:** In RimWorld UI, when disabling an interactive element (`GUI.enabled = false`), users can be confused if there's no explanation. Adding a `TooltipHandler.TipRegion` specifically to disabled elements natively manages hover without `Mouse.IsOver` and greatly improves accessibility.
**Action:** Always include a `TooltipHandler.TipRegion` on the `Rect` of buttons disabled via `GUI.enabled = false` to provide context.
