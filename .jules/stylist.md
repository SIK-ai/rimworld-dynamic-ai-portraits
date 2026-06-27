
## YYYY-MM-DD - Update Prompt Engineering UI Lists
**Action:** Refactored the custom list buttons (`newRow` and `spRow`) in `Source/ModSettings.cs`.
**Details:**
- Replaced manual `Mouse.IsOver(rect)` + `Widgets.DrawHighlight` with the native `Widgets.DrawHighlightIfMouseover`.
- Wrapped `Text.Anchor` and `Text.Font` assignments in `try/finally` blocks to ensure they are always restored even if an exception occurs during the label draw.
- Added mandatory `TooltipHandler.TipRegion` to both elements to explain their action to the user, providing the full text prompt on the `spRow` tooltip.
