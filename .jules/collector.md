## 2026-06-11 - Remove foreach allocations in UI_StoryBook.cs
**Learning:** Using 'foreach' in Unity GUI loops (like DoWindowContents) allocates Enumerator instances every frame, causing micro-stutters.
**Action:** Replaced 'foreach' loops with 'for' loops iterating over the 'elements' List in Source/StoryEngine/UI_StoryBook.cs.
