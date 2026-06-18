## $(date +%Y-%m-%d) - Prevented traversal
**Vulnerability:** Path parameter was unsanitized.
**Learning:** Always sanitize IO.
**Prevention:** Used `Replace("..", "_")`.
