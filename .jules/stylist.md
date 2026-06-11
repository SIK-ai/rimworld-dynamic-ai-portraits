## 2026-06-11 - Replace absolute pixel sizes with relative layouts in Gallery footer
**Learning:** Using relative calculations like `float fBtnW = (footer.width - 12f) / 3f;` ensures that buttons scale proportionally to their container, avoiding overlapping or tiny buttons when resolutions change. Tooltips are easily integrated with `TooltipHandler.TipRegion(rect, text)` on the calculated rects.
**Action:** Replaced fixed `130f` pixel button widths in `Dialog_PawnGallery` footer with dynamic relative widths, and added mandatory tooltips to all buttons.
