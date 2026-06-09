## 2026-06-09 - Prevent API Key Leakage in UnityWebRequest Errors
**Vulnerability:** UnityWebRequest's `request.error` string often includes the full requested URL, which can inadvertently log sensitive query parameters like API keys (e.g., `?key=YOUR_KEY`) when errors occur.
**Learning:** Hardcoding API keys into URLs directly exposes them to leakage when standard HTTP error handling passes the raw error string to logs or UI elements without sanitization.
**Prevention:** Always parse and scrub URLs or query parameters from `request.error` when passing credentials via URL, or better yet, pass sensitive tokens in HTTP headers (`Authorization: Bearer`) instead of the URL string.
