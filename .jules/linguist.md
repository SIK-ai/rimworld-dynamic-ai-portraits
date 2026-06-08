## 2026-06-08 - Extract strings from UI_StoryBook
**Action:** Replaced hardcoded UI strings in UI_StoryBook.cs with keyed translations and added caching via lazy-initialized fields to avoid .Translate() inside the hot DoWindowContents loop.
**Learning:** Verified that string formatting with .Translate(arg) is safely passed through and correctly formats placeholders. Using properties with null-coalescing is a very clean way to cache strings.
