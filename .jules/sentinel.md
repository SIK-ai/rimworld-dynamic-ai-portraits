## 2026-06-11 - Fix API key leak in request.error callbacks
**Vulnerability:** Unsanitized `request.error` was passed directly into error callbacks in `RunLLMPrompt` and `DownloadVideoBytes`, which could expose API keys present in query parameters (e.g. `?key=...`) if an HTTP error occurs and the URL is included in the exception message.
**Learning:** Even if the response body is scrubbed, the URL itself within `request.error` can leak credentials. This codebase had some manual scrubbing, but missed these two locations.
**Prevention:** Always scrub the entire error string (including UnityWebRequest properties like `request.error`) for known secrets before passing it to callbacks or logs.
