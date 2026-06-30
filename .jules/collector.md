## 2023-10-27 - GC allocation reduction in UI hot paths
**Learning:** `foreach` loops on collections and instantiating arrays within `OnGUI` or methods called by it (like `GetPortraitTexture`) cause memory allocations every frame, leading to GC churn and micro-stutters.
**Action:** Replaced `foreach` loops with `for` loops in `UI_StoryBook.DoWindowContents` and `UI_AIPortraitCard.GetPortraitTexture`. Cached the `allFramings` array as a static readonly field instead of re-allocating it.
