## 2026-06-08 - Fix API Key Leak in Error Messages
**Vulnerability:** API keys could be leaked in plaintext logs via `request.error` and `request.downloadHandler.text` in `AsyncAIClient.cs` when UnityWebRequest fails.
**Learning:** UnityWebRequest often embeds query parameters (like `?key=...`) directly into its `request.error` messages.
**Prevention:** Always scrub known sensitive strings from HTTP error payloads before passing them to logs or error callbacks.
