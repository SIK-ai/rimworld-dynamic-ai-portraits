## 2026-06-10 - Prevent API Key Leakage in UnityWebRequest Errors
**Vulnerability:** `UnityWebRequest.error` can leak sensitive query parameters (like API keys) when returning error messages from failed requests.
**Learning:** When passing URLs containing query-based secrets (like `?key=SECRET`), Unity's internal network error string may include the full URL, exposing the secret in plaintext logs or callbacks.
**Prevention:** Always dynamically scrub the secret (e.g. `Replace(apiKey, "[REDACTED]")`) from `request.error` before logging or returning it, even if a centralized `SanitizeLog` function is used elsewhere.
