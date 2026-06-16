## 2024-05-18 - Extract UI Strings to XML
**Observation:** Hardcoded UI strings are present in various files such as `UI_StoryBook.cs` and `StoryOrchestrator.cs`.
**Action:** Extracting `"Colony Storybook"`, `"[Missing Panel: "`, `"No stories generated yet. Enable the Story Engine in Mod Settings and wait for a day to pass."`, `"No story files found in "`, `"Error loading story: "`, `"Open Folder"`, `"Reload Story"` to `Languages/English/Keyed/DynamicAIPortraits.xml` and replacing them with `.Translate()`.
**Learning:** Found string usages in `Widgets.Label` and `Widgets.ButtonText` that need translation logic.
