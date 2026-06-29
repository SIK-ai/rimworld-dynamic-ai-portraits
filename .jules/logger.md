## 2024-05-18 - Wrap unconditional Log.Message and empty catch blocks with DevMode
**Action:** Found multiple unconditional `Log.Message` calls and silent `catch` blocks in `AsyncAIClient.cs` and `StoryEngine/UI_StoryBook.cs` and other files. Wrapped them in `if (Verse.Prefs.DevMode)` and added DevMode-guarded warnings for silent exceptions to avoid spamming the player log in production.
