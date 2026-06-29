## 2024-06-29 - Extracted strings in UI_StoryBook.cs
- Extracted hardcoded UI strings in `Source/StoryEngine/UI_StoryBook.cs` to `1.5/Languages/English/Keyed/UI_StoryBook.xml`.
- Cached parameterized formatting string `AIP_StoryBook_MissingPanel` during `UI_StoryBook` constructor initialization to prevent excessive allocations during the `DoWindowContents` hot UI loop.
