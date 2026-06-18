
## 2026-06-18 - Custom Button Hover & Anchor State
**Observation:** `DrawButton` manually adjusted background color for hover states and altered `Text.Anchor` without safely restoring it.
**Action:** Applied `Widgets.DrawHighlightIfMouseover(rect)` for native hover feel and wrapped the `Text.Anchor` mutation in a `try-finally` block.
**Learning:** Unity GUI rect math and styling trick: Always restore `Text.Anchor` in a `finally` block so an exception doesn't corrupt UI layout for the rest of the frame.
