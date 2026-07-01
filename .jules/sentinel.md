
## 2024-07-01 - Prevent API Key Leaks in UnityWebRequest Errors
**Vulnerability:** HTTP error properties (`UnityWebRequest.error` or `downloadHandler.text`) echo the requested URL on failure, inadvertently leaking API keys passed as query parameters (e.g. `?key=...`).
**Learning:** Unity WebRequest properties expose full URLs in plain text when returning error statuses.
**Prevention:** Always sanitize error strings and replace query-bound API keys (e.g., `.Replace(apiKey, "[REDACTED]")`) before logging or passing them to user-visible callbacks.
