## 2024-06-28 - Localization Update
**Action:** Extracted hardcoded English strings in `Source/StoryEngine/UI_StoryBook.cs` to `.Translate()` calls.
**Strings:** Moved "Colony Storybook", missing panels, "Open Folder", "Reload Story", and various exception messages to `StoryBook.xml`.
**Prevention:** Cached `.Translate()` calls within the `UI_StoryBook` constructor for strings rendered inside `DoWindowContents` hot loop to avoid severe performance degradation.
**Refinement:** Cached `AIP_StoryBookMissingPanel` format string as well to strictly avoid `.Translate()` in edge-case error rendering within the `DoWindowContents` loop.
