## 2026-06-20 - UI Enhancement: Pawn Gallery DrawTile
**Learning:** Always use Widgets.DrawHighlightIfMouseover(rect) instead of manual Mouse.IsOver checks. TooltipHandler.TipRegion should be called unconditionally for complex UI components.
**Action:** Refactored the DrawTile method in Dialog_PawnGallery to use proper RimWorld UI conventions.
