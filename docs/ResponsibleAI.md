# Responsible AI - RentIt

## AI Usage
GitHub Copilot is used for code generation, unit testing,
refactoring, debugging and documentation.

## Human Oversight
AI-generated code is reviewed by the developer before use.
All 12 unit tests passed after refactoring.

## Security and Privacy
MCP tools use JWT authentication.
Booking retrieval requires administrator access.
MCP tools provide read-only access.
Credentials must not be committed to GitHub.
Only sample booking data is used for AI demonstrations.

## Grounding and Accuracy
The RAG tool retrieves relevant project documentation.
Copilot generates answers using retrieved context.
Missing information must not be fabricated.

## Limitations
Keyword-based retrieval may miss relevant information.
AI-generated answers require human verification.
Dependency vulnerability warnings remain unresolved.
Microsoft Foundry deployment is pending Azure access.
Local HTTP is intended for development only.
