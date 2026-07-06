## 2024-05-24 - Add tooltips to disabled buttons in ModSettings

**Learning:** When disabling an interactive element or button (`GUI.enabled = false`), it is a recommended UX practice to add an unconditional `TooltipHandler.TipRegion` to the corresponding `Rect` to explain the reason the element is disabled, reducing user confusion.

**Action:** Consistently add `TooltipHandler.TipRegion` explanations to disabled buttons, especially in complex UIs like ModSettings where the reason for being disabled (e.g. no item selected, process already running) might not be immediately obvious.
