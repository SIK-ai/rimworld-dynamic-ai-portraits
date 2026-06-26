## 2024-06-26 - Prevent API key leakage in asynchronous coroutine chains
**Vulnerability:** The Google AI Studio API key was being leaked in plain text into the application logs through the `request.error` message when the HTTP request failed in `DownloadVideoBytes`.
**Learning:** Even if the root API call scrubs the key properly, downstream coroutines (like video download) that re-append the key to the URL can inadvertently leak it if they don't implement the same inline scrubbing logic on their local `request.error` output.
**Prevention:** Always pass the API key explicitly into downstream coroutines and apply inline redaction (`Replace(apiKey, "[REDACTED]")`) to any error messages generated from web requests that include the key in the URL.
