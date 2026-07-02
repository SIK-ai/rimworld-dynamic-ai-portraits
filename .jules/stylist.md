## YYYY-MM-DD - Replaced manual mouseover highlight with Widgets.DrawHighlightIfMouseover
**Learning:** Replaced manual `if (Mouse.IsOver(rect)) { Widgets.DrawHighlight(rect); }` patterns with idiomatic `Widgets.DrawHighlightIfMouseover(rect)`. This handles hover states natively and concisely.
**Action:** Applied this change to the gallery tile drawing in `UI_AIPortraitCard.cs` and `ModSettings.cs`.
