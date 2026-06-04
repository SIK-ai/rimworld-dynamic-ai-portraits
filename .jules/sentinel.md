## 2026-06-04 - HTTP Error Callback Credential Leak
**Vulnerability:** Isolated coroutine `RunLLMPrompt` bypassed centralized sanitization and leaked `apiKey` via `request.error` or `errBody` in direct callback invocations on HTTP failures.
**Learning:** Centralized logging sanitizers do not protect isolated callbacks.
**Prevention:** Always inline-scrub sensitive parameters from error messages before calling callbacks in isolated methods.
