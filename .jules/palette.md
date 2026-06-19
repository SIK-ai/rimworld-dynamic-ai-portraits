## 2024-05-26 - Missing Hover States on Custom UI Elements
**Learning:** RimWorld's `Widgets.ButtonInvisible` is excellent for making custom UI areas interactive (like image thumbnails), but it provides zero visual feedback by default, leaving users unaware they can click.
**Action:** Whenever using `Widgets.ButtonInvisible`, always pair it with a manual hover check using `Mouse.IsOver(rect)` and a visual change, such as `Widgets.DrawHighlight(rect)` or a background color adjustment, to ensure discoverability.
## 2026-06-19 - Add click-outside to dismiss for image lightbox
**Learning:** Adding closeOnClickedOutside = true to modal popups or lightboxes is a crucial micro-UX improvement that significantly enhances accessibility and smooth interaction.
**Action:** Always check for closeOnClickedOutside or implement it when adding modal previews or popups.
