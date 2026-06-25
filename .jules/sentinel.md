## 2024-05-18 - Fix API key leakage in error callbacks
**Vulnerability:** \`UnityWebRequest.error\` and \`UnityWebRequest.downloadHandler.text\` in LLM prompt and \`DownloadVideoBytes\` in \`Source/AsyncAIClient.cs\` leaked the plaintext API key when the URL (which contained the key) was included in the HTTP error message.
**Learning:** Constructing URLs manually with API keys exposes the key to error messages and logs if not explicitly scrubbed.
**Prevention:** Always scrub the API key from error strings before passing them back in callbacks or logging them.
