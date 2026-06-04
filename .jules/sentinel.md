## 2026-06-04 - [Prevent Credential Leakage in Isolated Coroutines]
**Vulnerability:** HTTP failure callbacks in isolated coroutines (like `RunLLMPrompt`) leaked API keys through unscrubbed `UnityWebRequest.error` or `downloadHandler.text` strings.
**Learning:** Centralized logging sanitizers (like `SanitizeLog`) do not protect isolated methods that bypass them and return errors directly via callbacks.
**Prevention:** Always inline-scrub sensitive parameters (like `apiKey`) from error messages before calling error callbacks in isolated methods to prevent credential leakage.
