## 2026-06-13 - Unsanitized API Keys in UnityWebRequest Errors
**Vulnerability:** HTTP request errors from UnityWebRequest (request.error) containing API keys were being passed unsanitized to callbacks, which logs the error.
**Learning:** UnityWebRequest.error can include the full request URL with query parameters.
**Prevention:** Always wrap UnityWebRequest.error with the project's credential sanitization function before passing it to logging or callbacks.
