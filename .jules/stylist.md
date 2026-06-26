## YYYY-MM-DD - [DrawButton Hover State and Anchor Restoration]
**Observation:** `DrawButton` in `UI_AIPortraitCard.cs` used manual math (`bgColor.r += 0.1f;`) to handle hover states and lacked `try/finally` blocks for `Text.Font` and `Text.Anchor` restoration.
**Design:** Replaced manual color shifting with RimWorld's native `Widgets.DrawHighlightIfMouseover(rect)` and wrapped text layout modifications in a robust `try/finally` block to ensure UI state is consistently reset.
