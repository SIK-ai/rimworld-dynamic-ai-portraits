## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2026-06-08 - Adding Audio Feedback to Custom Buttons
**Learning:** RimWorld's `Widgets.ButtonInvisible` allows creation of custom hit areas, but does not inherently trigger an audio event. A silent UI can cause confusion about whether a click registered.
**Action:** When utilizing `Widgets.ButtonInvisible` for interactive elements, implement `SoundDefOf.Click.PlayOneShotOnCamera(null);` to provide auditory feedback alongside any visual changes. Ensure `using Verse.Sound;` is included at the top of the file to access this method.
