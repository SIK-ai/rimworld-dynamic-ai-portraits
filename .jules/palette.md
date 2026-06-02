## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2024-05-27 - Added Missing Audio Feedback on Custom UI Buttons
**Learning:** RimWorld's `Widgets.ButtonInvisible` does not trigger auditory feedback upon clicking. Users might click an element but not be certain if the input was registered.
**Action:** Always append `SoundDefOf.Click.PlayOneShotOnCamera(null);` within the click evaluation block for `Widgets.ButtonInvisible` to ensure consistent audio interactions across the app's components.
