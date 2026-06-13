## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2026-06-13 - Unlabeled Icon-Only UI Components (Foldouts)
**Learning:** Icon-only elements acting as foldouts (like `+` / `-`) or pure icon buttons lack inherent context without textual explanation. While `Widgets.ButtonText` provides a default hover background, it doesn't convey function.
**Action:** Always wrap standard interactive foldouts or bare icons with `TooltipHandler.TipRegion(rect, "description")` acting as an ARIA label equivalent to ensure proper accessibility and usability context.
