# ADR 0005: Use ASP.NET Identity and JWT

## Status
Accepted

## Context
The system requires authentication and role-based authorization. Users can have roles such as Student, Lecturer and Admin. Some endpoints must be available only for specific roles.

## Decision
We decided to use ASP.NET Core Identity for user and role management and JWT tokens for stateless API authentication. Identity implementation is kept in the Infrastructure layer. The Application layer communicates with identity functionality through abstractions such as IIdentityService and IRoleIdentityService.

## Consequences
The system supports secure authentication and role-based access control. JWT tokens allow the API to authorize users without server-side sessions. Keeping Identity in Infrastructure preserves Clean Architecture dependencies.