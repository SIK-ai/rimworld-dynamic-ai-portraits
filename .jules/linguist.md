## 2024-06-07 - Localization update for Storybook UI
**Action:** Extracted hardcoded English strings from `Source/StoryEngine/UI_StoryBook.cs` to a new Keyed XML file `Languages/English/Keyed/StoryEngine.xml`.
**Learning:** Verified standard UI strings could be directly translated using `.Translate()` including strings with format arguments which used `.Translate(arg)`.
