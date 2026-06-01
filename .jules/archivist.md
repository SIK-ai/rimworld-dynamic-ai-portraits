## 2026-06-01 - Explicit Working Lists for Scribe_Collections
**Learning:** Collections exposed using Scribe_Collections.Look require explicit working lists for correct dictionary serialization and their null checks must occur during LoadSaveMode.PostLoadInit to avoid missing loaded data references.
**Action:** Added List<T> working lists for dictionary scribing and moved dictionary null checks to PostLoadInit in ModSettings.cs.
