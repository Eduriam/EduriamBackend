# Development conventions

High-level conventions for API behavior:

- Controller routes are kebab-cased from controller names.
- Use `BaseApiController` for user API endpoints.
- Use `BaseCmsApiController` for CMS API endpoints.
- Use `BaseInternalController` for internal endpoints.
- Throw typed application exceptions for expected errors and let the global exception middleware return `ProblemDetails`.

For project-specific coding conventions, follow the repository standards used in code review.
