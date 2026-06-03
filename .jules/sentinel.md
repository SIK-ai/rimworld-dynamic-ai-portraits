## 2026-06-03 - Prevent API Key Leak in RunLLMPrompt
**Vulnerability:** The isolated `RunLLMPrompt` method returned HTTP error details directly to callbacks without scrubbing the `apiKey` passed as a parameter.
**Learning:** Centralized logging sanitizers (like `SanitizeLog`) do not protect isolated coroutines that bypass them and return errors directly via callbacks.
**Prevention:** Always inline-scrub sensitive parameters (like `apiKey`) from error messages before calling error callbacks in isolated methods to prevent credential leakage on HTTP failures.
