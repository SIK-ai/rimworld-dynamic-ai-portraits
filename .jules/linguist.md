## 2026-06-12 - Extract strings from UI_StoryBook
**Observation:** Hardcoded English strings were found in UI_StoryBook.cs for the Story Engine feature.
**Action:** Created Languages/English/Keyed/StoryBook.xml with new keys and replaced all hardcoded UI labels and warnings with .Translate() in Source/StoryEngine/UI_StoryBook.cs.
