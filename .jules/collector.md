## 2026-06-10 - [GC Allocation Reduction in UI components]
**Action:** Replaced foreach loops with for loops in hot paths DoWindowContents in Source/StoryEngine/UI_StoryBook.cs to avoid GC allocations from enumerators.
**Learning:** foreach loops on Lists create enumerator allocations that cause GC spikes. Using for loops directly indexes elements avoiding this allocation.
