## 2024-05-18 - [Safe Anchor Restoring and Hover Highlights]
**Learning:** Text.Anchor and GUI.color changes should be scoped correctly, preferably with `try...finally` to avoid leaking styling to other widgets in RimWorld UI.
**Action:** Implemented `Widgets.DrawHighlightIfMouseover` for hover states and wrapped `Text.Anchor` changes in `try { ... } finally { Text.Anchor = TextAnchor.UpperLeft; }` to ensure safety in `UI_AIPortraitCard.cs`.
