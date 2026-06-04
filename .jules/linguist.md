## 2026-06-04 - Localize StoryBook UI
**Action:** Added Translations to `UI_StoryBook.cs` and `Languages/English/Keyed/AIPortraits_StoryBook.xml`. Used lazy evaluation cache for text rendered in `DoWindowContents`.
**Learning:** Always use lazy evaluation cache for translations rendered in hot loops like `DoWindowContents` or `OnGUI` to avoid re-evaluating translations per frame.
