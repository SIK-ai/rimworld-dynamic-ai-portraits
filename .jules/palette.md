## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## 2026-06-15 - Adding accessibility context to symbol-only IMGUI buttons
**Learning:** In RimWorld IMGUI, symbol-only buttons (like `+` or `-` using `Widgets.ButtonText`) lack accessibility context. Users who rely on screen readers or those who need extra guidance may not intuitively understand what a standalone `+` does in a busy UI.
**Action:** To provide an equivalent to an ARIA label, define the target `Rect` explicitly and apply `TooltipHandler.TipRegion(rect, "description")` before drawing the button. This adds hover context without cluttering the visible interface.
