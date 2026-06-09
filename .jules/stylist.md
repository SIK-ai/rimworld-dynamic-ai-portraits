## 2026-06-09 - Refactored custom button hover and text state
**Learning:** DrawHighlightIfMouseover must be called after the background fill. When modifying global text styling (Text.Font or Text.Anchor), wrap it in try-finally to prevent global UI state bleed.
**Action:** Replaced manual mouse-over color boosts with DrawHighlightIfMouseover in UI_AIPortraitCard.cs, and wrapped global Text modifiers in try-finally blocks.
