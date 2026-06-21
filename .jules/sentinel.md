## 2024-06-21 - Fix API key leak in LLM and video download errors
**Vulnerability:** API keys were being leaked into logs and error messages when HTTP requests to external APIs (LLM, Video) failed.
**Learning:** `UnityWebRequest` errors (`request.error` or `request.downloadHandler.text`) can contain the full URL path, which includes the API key if passed as a query parameter (e.g. `?key=...`). The error string must be explicitly sanitized.
**Prevention:** Always scrub known sensitive strings (like the API key used in the request) from any error objects (`request.error`, raw text bodies) before passing them back in callbacks, logging them, or exposing them to the UI.
