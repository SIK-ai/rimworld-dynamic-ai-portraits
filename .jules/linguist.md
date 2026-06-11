## 2026-06-11 - Extracted Strings in StoryEngine classes
**Action:** Replaced hardcoded strings in `UI_StoryBook.cs` and `StoryArtDirector.cs` with `.Translate()` and added corresponding entries to `AIPortraits_Keys.xml`. Cached `AIP_ColonyStorybook.Translate()` to avoid doing it per-frame in `DoWindowContents`.
**Learning:** Remember to correctly use `.Translate(arg)` for formatted strings. Caching in UI class initializers avoids performance impacts in hot loops.
