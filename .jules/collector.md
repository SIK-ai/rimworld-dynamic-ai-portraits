
## 2026-06-06 - UI_StoryBook DoWindowContents Allocation Reduction
**Action:** Replaced `foreach (var el in elements)` with a `for` loop in UI_StoryBook.cs DoWindowContents.
**Learning:** Found an enumeration GC allocation in the hot path `DoWindowContents`. Since `elements` is a `List<ContentElement>`, using `foreach` allocates an enumerator every frame. Switching to `for` eliminates this GC spike.
