## Stylist: UI Element Enhancements

**Observation:** Several UI elements in `Source/UI_AIPortraitCard.cs` were manually handling hover states by incrementing background color RGB values or wrapping `Widgets.DrawHighlight` in a `Mouse.IsOver` check. Also, `Text.Anchor` and `Text.Font` state restoration was performed without the safety of `try/finally` blocks, risking global UI state corruption if an exception occurred during rendering.

**Design Action:** Refactored `DrawStyleButton`, `DrawButton`, `DrawCenteredLabel`, and methods within `Dialog_PawnGallery` (`DoWindowContents`, `DrawTile`) to utilize standard Ludeon IMGUI paradigms. Hover states now correctly use `Widgets.DrawHighlightIfMouseover(rect)`, and all text state modifications are safely wrapped within `try/finally` blocks. Tooltips (`TooltipHandler.TipRegion`) have been maintained and are not guarded by hover checks.
