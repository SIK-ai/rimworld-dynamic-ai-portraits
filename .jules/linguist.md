## YYYY-MM-DD - Extracted UI_StoryBook localization
**Learning:** Hardcoded strings in `DoWindowContents` should be extracted to `Keyed` XML and cached at the class level instead of using `.Translate()` in the hot loop to prevent allocations.
**Action:** Created `AIPortraits_StoryBook.xml` with "Colony Storybook", "Open Folder", "Reload Story" strings and added cached strings to `UI_StoryBook`.
