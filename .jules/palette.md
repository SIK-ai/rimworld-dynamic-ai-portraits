## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2026-05-31 - Missing Audio Feedback on Custom Buttons
**Learning:** In RimWorld's UI framework, `Widgets.ButtonInvisible` does not automatically play a click sound, which makes interactive custom elements feel unresponsive or broken when clicked.
**Action:** Whenever using `Widgets.ButtonInvisible` for interactivity, always manually add `SoundDefOf.Click.PlayOneShotOnCamera(null);` (or an appropriate alternative sound) to provide clear auditory feedback to the user.
