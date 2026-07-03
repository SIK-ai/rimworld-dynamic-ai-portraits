## YYYY-MM-DD - Removed foreach loops in OnGUI
**Location:** `Source/StoryEngine/UI_StoryBook.cs` in `DoWindowContents`.
**Finding:** Iterating over `List<ContentElement>` with `foreach` allocates an enumerator. Replaced with `for` loops to reduce memory churn.
