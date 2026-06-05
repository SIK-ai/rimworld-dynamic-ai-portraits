## 2024-05-20 - [Log hygiene]
**Action:** Wrapped Log.Message calls in StoryOrchestrator and StoryArtDirector with if (Prefs.DevMode).
**Learning:** A spammed log hides the real errors. Wrap debug logs in Prefs.DevMode.
