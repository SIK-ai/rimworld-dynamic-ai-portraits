## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## 2026-06-07 - [Add missing sound feedback to invisible buttons in portrait cards]
**Learning:** In RimWorld's UI framework, `Widgets.ButtonInvisible` does not automatically play a click sound, making it hard for users to tell when a click has been registered on custom buttons. This leads to poor interaction feedback, especially on important action buttons like 'New', 'Save', or 'Gallery'.
**Action:** When using `Widgets.ButtonInvisible` for interactive elements that act as primary buttons, always manually add `SoundDefOf.Click.PlayOneShotOnCamera(null);` to provide auditory feedback and improve UX.
