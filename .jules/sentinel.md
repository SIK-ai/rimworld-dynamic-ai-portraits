## YYYY-MM-DD - API Key Leak in HTTP Errors
**Vulnerability:** API keys passed in URL parameters were leaked when `UnityWebRequest.error` exposed the full URL.
**Learning:** `UnityWebRequest.error` often includes the request URL on failure. If secrets are in the URL path or query parameters, they will be leaked in standard error logs.
**Prevention:** Always scrub the error message using string replacement against known secrets before logging or passing it to error callbacks.
