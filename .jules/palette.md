## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2026-06-14 - Symbol-Only Buttons Lack Context
**Learning:** In RimWorld's IMGUI, symbol-only buttons (like `+` or `-` using `Widgets.ButtonText`) lack accessibility context for screen readers or hover exploration, unlike standard web buttons where `aria-label` can be added.
**Action:** To provide an equivalent to an ARIA label for symbol-only buttons, explicitly extract the target `Rect` and apply `TooltipHandler.TipRegion(rect, "description")` immediately before or after drawing the button.
