## YYYY-MM-DD - RimWorld UI Enhancements
**Learning:** Replaced manual `Mouse.IsOver` and `Widgets.DrawHighlight` patterns with the idiomatic `Widgets.DrawHighlightIfMouseover(rect)` for better UI performance and cleaner code. Added tooltips to disabled UI elements to improve UX.
**Action:** Applied changes to `UI_AIPortraitCard.cs` and `ModSettings.cs` ensuring disabled states clearly explain their rationale.
