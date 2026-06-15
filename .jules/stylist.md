## 2026-06-15 - Native UI Elements & Safe Anchor State
**Learning:** Manual brightness modifications via `Mouse.IsOver` are un-Ludeon-like. Native RimWorld UIs use `Widgets.DrawHighlightIfMouseover(rect)`. Additionally, UI state changes like `Text.Anchor` must always be restored within a `try...finally` block to prevent UI state leakage if an exception occurs.
**Action:** Replaced manual color modification in `DrawButton` with `Widgets.DrawHighlightIfMouseover` and wrapped text anchoring in `try...finally`.
