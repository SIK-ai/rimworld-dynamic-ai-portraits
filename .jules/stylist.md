## YYYY-MM-DD - Gallery Tile UX & Safe Anchor Restoration
**Learning:** `TooltipHandler.TipRegion` handles its own screen rect tracking and hover delays natively, so it should be unconditionally called outside `Mouse.IsOver` blocks. `Text.Anchor` changes must be guarded with `finally` blocks to prevent global UI state leaks.
**Action:** Removed redundant `Mouse.IsOver` for gallery tiles, used `Widgets.DrawHighlightIfMouseover`, and properly wrapped the empty gallery state's text anchor change in a try-finally block.
