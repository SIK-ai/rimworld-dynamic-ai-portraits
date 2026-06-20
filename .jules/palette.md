## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.

## 2026-06-20 - Adding closeOnClickedOutside to popups
**Learning:** For popups/lightbox windows that are purely for viewing or previewing content (like image galleries or storybooks), it's highly intuitive to close them by clicking outside rather than forcing the user to hunt for a close button.
**Action:** Add `closeOnClickedOutside = true` to the constructor of `Window` subclasses that serve as lightboxes or read-only viewers to enhance user interaction smoothness.
