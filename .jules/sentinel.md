## 2026-06-12 - Fix API Key Leakage in Error Callbacks
**Vulnerability:** API keys were being leaked into error logs through un-sanitized callbacks in `RunLLMPrompt` and `DownloadVideoBytes`, as `request.error` frequently includes the full requested URL (which has `?key=...` appended to it).
**Learning:** Even if `SanitizeLog` exists to scrub keys globally based on `settings`, isolated coroutines that accept `apiKey` directly as an argument can bypass it if they return plain `request.error` to their callers.
**Prevention:** Always manually scrub the specific credential parameter from any `UnityWebRequest` error text or response body before passing it backwards through a callback, particularly when the authentication is appended to the URL instead of headers.
