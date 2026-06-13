## 2026-06-13 - Proportional layout scaling for UI_StoryBook footer
**Learning:** Hardcoding pixel widths (like `150f`) in UI elements causes issues when the UI is scaled or elements are added/removed.
**Action:** Replaced absolute `150f` widths with dynamic proportional scaling logic based on the container width (`(container.width - (spacing * (numElements - 1))) / numElements`).
