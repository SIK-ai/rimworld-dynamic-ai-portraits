## 2026-06-06 - Prevent API key leakage in raw UnityWebRequest.error logs
**Vulnerability:** Found places where `request.error` was returned directly in callbacks without sanitization, potentially leaking API keys when URLs contain them as query parameters.
**Learning:** Even when the main response body is scrubbed, Unity's `request.error` often includes the full failing URL. If the URL contains an inline API key (e.g. `?key=ABC`), it will bypass standard settings-based scrubbing if not carefully redacted.
**Prevention:** Always inspect and redact `request.error` explicitly in HTTP failure blocks before passing the error message up to callbacks or logs.
