## 2026-06-01 - [API Key Leakage in Coroutines]
**Vulnerability:** API keys were being leaked via `request.error` in error callbacks for isolated coroutines (`RunLLMPrompt` and `DownloadVideoBytes`).
**Learning:** Centralized logging sanitizers (like `SanitizeLog`) do not protect isolated coroutines that bypass them and return errors directly via callbacks.
**Prevention:** Always inline-scrub sensitive parameters (like `apiKey`) from error messages (e.g., `UnityWebRequest.error`) before calling error callbacks in isolated methods to prevent credential leakage on HTTP failures.
