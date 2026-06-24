
## 2024-05-24 - Removed GC allocations in StoryLogTracker
**Optimization:** Replaced LINQ and local HashSets in PollNativeLogs with class-level caches, and replaced File.ReadAllLines with StreamReader in PollExternalLogs.
