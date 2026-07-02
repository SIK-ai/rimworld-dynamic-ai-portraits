## YYYY-MM-DD - [Use DrawHighlightIfMouseover instead of Mouse.IsOver]
**Learning:** Found several places where hover highlighting is done manually using `if (Mouse.IsOver(rect)) { Widgets.DrawHighlight(rect); }`.
**Action:** Replace manual hover highlighting with the idiomatic `Widgets.DrawHighlightIfMouseover(rect)` function, which handles this more efficiently and concisely in the RimWorld UI.
## YYYY-MM-DD - [Added tooltips for disabled buttons]
**Learning:** Found several buttons that disable without explaining why. Adding tooltips to disabled states improves the user experience by clarifying required conditions.
**Action:** Always add an unconditional `TooltipHandler.TipRegion` to the `Rect` of disabled UI elements.
