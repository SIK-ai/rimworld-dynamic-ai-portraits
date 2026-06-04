## 2024-05-31 - [Prevent API Key Leakage in Isolated Coroutines]
**Vulnerability:** Isolated coroutine `RunLLMPrompt` leaked the API key when passing `request.error` directly to the error callback on HTTP failure (because `request.error` includes the full URL which contains the key).
**Learning:** Centralized logging tools (`SanitizeLog`) do not protect coroutines that bypass them and return errors directly via callbacks.
**Prevention:** Always inline-scrub sensitive parameters from error messages (e.g., `UnityWebRequest.error`) before calling error callbacks in isolated methods.
