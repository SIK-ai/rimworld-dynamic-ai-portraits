## 2026-06-12 - Native buttons and proportional layouts
**Learning:** Native RimWorld styling for buttons requires Widgets.DrawHighlightIfMouseover instead of manual color tweaks. Safe text anchors via try-finally block prevent bleeding layout issues. In UI layouts, calculate proportion width dynamically `(container.width - (spacing * (numElements - 1))) / numElements` rather than using absolute pixels.
**Action:** Used Widgets.DrawHighlightIfMouseover, added try-finally block for Text.Anchor, and refactored UI_StoryBook's footer with proportional widths.
