## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2026-06-05 - Missing Auditory Feedback on Invisible Buttons
**Learning:** RimWorld's `Widgets.ButtonInvisible` doesn't automatically play the standard UI click sound. Without auditory feedback, users might doubt if their click was registered, leading to a poor interactive experience.
**Action:** Always manually call `SoundDefOf.Click.PlayOneShotOnCamera(null);` (requiring the `using Verse.Sound;` directive) when defining a successful click interaction on a custom invisible button.
