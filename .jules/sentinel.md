## 2024-05-15 - Fix API Key Leak in HTTP Error Callbacks
**Vulnerability:** API keys passed as URL query parameters were leaking in error messages constructed from `request.error` and `request.downloadHandler.text` when HTTP requests failed (e.g., in `RunLLMPrompt` and `DownloadVideoBytes`).
**Learning:** In Unity `UnityWebRequest`, error properties echo the requested URL. When APIs require keys via query strings, these properties inadvertently expose the secrets.
**Prevention:** Always dynamically replace the specific `apiKey` string in error messages or logs with `[REDACTED]` prior to invoking callbacks or writing to logs.
