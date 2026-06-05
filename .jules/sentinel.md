## 2026-06-05 - [CRITICAL] Fix API Key Leak in LLM prompt and video download
**Vulnerability:** The API key was not sanitized from the `request.error` message in `RunLLMPrompt` and `DownloadVideoBytes` when an HTTP error occurred.
**Learning:** External API errors often include the full request URL in their error responses, which can inadvertently leak query parameter secrets (like API keys) if logged verbatim.
**Prevention:** Always sanitize the raw HTTP error messages (`request.error`) to strip sensitive credentials before returning them to callbacks or writing them to application logs.
