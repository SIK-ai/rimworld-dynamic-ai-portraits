## 2024-06-20 - API Key Leak in Error Messages
**Vulnerability:** API keys exposed in HTTP error strings for RunLLMPrompt and DownloadVideoBytes.
**Learning:** request.error and request.downloadHandler.text can contain the full URL including query parameters or other sensitive data, leaking API keys into logs via callbacks.
**Prevention:** Inline scrub request.error and request.downloadHandler.text replacing apiKey with [REDACTED] before passing to callbacks.
