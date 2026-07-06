## YYYY-MM-DD - API Key Leak via UnityWebRequest URL Parameters
**Vulnerability:** API keys passed as URL parameters (e.g. `?key=...`) can be leaked in plaintext logs when `UnityWebRequest` fails and its error message or download handler text is printed, because `request.error` includes the full requested URL.
**Learning:** `UnityWebRequest.error` includes the original URL which compromises any sensitive data appended to the query string.
**Prevention:** Always scrub sensitive URL parameters from `request.error` and `request.downloadHandler.text` before returning them in error callbacks or logging them.
