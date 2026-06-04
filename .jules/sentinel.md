## 2026-06-02 - Prevent API Key Leak in Isolated Coroutines
**Vulnerability:** The isolated coroutine `RunLLMPrompt` leaked its `apiKey` parameter via `request.error` directly to error callbacks on HTTP failure.
**Learning:** Centralized log sanitizers (like `SanitizeLog`) that depend on global settings do not protect isolated methods that bypass them. If `request.error` includes the URL, any appended keys are exposed.
**Prevention:** Always inline-scrub sensitive parameters (like API keys) from error messages before calling callbacks in isolated methods.
