## 2024-06-23 - API Key Leak in UnityWebRequest Error Property
**Vulnerability:** API keys passed in URL parameters (like `?key=...`) leak in plain text through the `UnityWebRequest.error` string property when an HTTP failure occurs.
**Learning:** `SanitizeLog` correctly scrubs settings fields, but isolated coroutines passing keys directly fail to scrub the inherently leaky `request.error` string before passing it out to error callbacks.
**Prevention:** Defensively scrub strings like `request.error` and `request.downloadHandler.text` for sensitive data directly at the error site using `!string.IsNullOrEmpty` and `.Replace(key, "[REDACTED]")` before logging or callback propagation.
