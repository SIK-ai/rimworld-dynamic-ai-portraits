## 2026-06-01 - Translate UI Elements
**Action:** Extracted strings from UI_AIPortraitCard.cs and UI_StoryBook.cs to XML and replaced them with lazy-initialized `.Translate()` cache variables.
**Learning:** DoWindowContents is a hot loop similar to OnGUI, so `.Translate()` must be cached using lazy initialization to avoid performance issues and early translation database access issues.
