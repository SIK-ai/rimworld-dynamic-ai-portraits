## 2026-06-16 - Add Tooltips to Symbol-Only Foldout Buttons
**Learning:** Symbol-only buttons (like `+` or `-` using `Widgets.ButtonText`) lack accessibility context in RimWorld's IMGUI.
**Action:** Provide an equivalent to an ARIA label by defining the target `Rect` explicitly and applying `TooltipHandler.TipRegion(rect, "description")` before drawing the button.
