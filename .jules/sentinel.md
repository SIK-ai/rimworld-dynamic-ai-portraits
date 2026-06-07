## 2026-06-07 - Prevent API Key Leakage in DownloadVideoBytes
**Vulnerability:** `UnityWebRequest.error` was leaking the raw URL with query parameters (including API keys) upon video download failure.
**Learning:** Even simple GET requests for media assets can leak sensitive query parameters if the raw `request.error` string is not sanitized before being returned to the UI or logs.
**Prevention:** Always scrub `request.error` of sensitive data (like `apiKey`) when the request URL includes it.
