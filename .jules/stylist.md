## 2026-06-10 - Refactored Custom UI Buttons
**Action:** Replaced manual brightness boosts on hover with Widgets.DrawHighlightIfMouseover(rect). Wrapped global UI state changes (Text.Font, Text.Anchor) in try...finally blocks.
**Learning:** Preventing UI state bleed by guaranteeing UI state restoration is critical. Standardizing hover interactions using Widgets improves code brevity and native RimWorld feel.
