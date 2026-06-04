## 2025-02-25 - [UI enhancement] Added Hover/Click states and Anchor best practices
**Action:**
- Applied Stylist guidelines to `Source/UI_AIPortraitCard.cs`.
- Replaced manual hover color adjustments with `Widgets.DrawHighlightIfMouseover`.
- Added missing click sound feedback via `SoundDefOf.Click.PlayOneShotOnCamera(null)` to `Widgets.ButtonInvisible` interactive elements.
- Replaced manual restoration of `Text.Font`, `Text.Anchor`, and `GUI.color` with robust `try...finally` blocks in `DrawStyleButton`, `DrawButton`, `DrawCenteredLabel`, and `Dialog_PawnGallery` elements.
**Learning:**
- Using `try...finally` to wrap `Text.Anchor` and `Text.Font` modifications prevents UI state leakage even if exceptions occur within drawing routines.
- `Widgets.DrawHighlightIfMouseover` is a built-in standard and should be favored over manual background color math tricks on hover.
