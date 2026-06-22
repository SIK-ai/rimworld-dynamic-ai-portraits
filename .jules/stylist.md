## 2024-05-15 - UI enhancement
**Observation:** `Mouse.IsOver` and `Widgets.DrawHighlight` are used manually in `Source/ModSettings.cs` instead of the more robust `Widgets.DrawHighlightIfMouseover`.
**Action:** Replaced `else if (Mouse.IsOver(rect)) Widgets.DrawHighlight(rect);` with `else Widgets.DrawHighlightIfMouseover(rect);` in `Source/ModSettings.cs` lines 1780 and 1797.
**Learning:** Relying on built-in RimWorld `Widgets` utility methods handles edge cases better and simplifies the code.
