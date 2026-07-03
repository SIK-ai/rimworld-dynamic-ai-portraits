## YYYY-MM-DD - API Key Leak in Video Download
**Vulnerability:** The `DownloadVideoBytes` method uses `request.error` directly when reporting failures. Because the `downloadUrl` contains the API key in the query string (`?key=...`), unity web request errors can reflect this URL, leaking the API key in logs or UI error messages.
**Learning:** Even helper methods for downloading files must sanitize their error outputs if the URL contains sensitive query parameters.
**Prevention:** Pass the API key to the download method and sanitize the error message, or strip query parameters from error strings entirely before passing them to callbacks.
