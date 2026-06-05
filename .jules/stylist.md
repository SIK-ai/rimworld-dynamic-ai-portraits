## 2026-06-05 - Add click sounds to invisible buttons
**Action:** Added `SoundDefOf.Click.PlayOneShotOnCamera(null);` to `Widgets.ButtonInvisible` checks in `Source/UI_AIPortraitCard.cs`.
**Learning:** `Widgets.ButtonInvisible` does not play sounds automatically, so manual auditory feedback should be added.
