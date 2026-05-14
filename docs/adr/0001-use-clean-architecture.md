# ADR 0001: Use Clean Architecture

## Status
Accepted

## Context
The application was initially implemented as a multilayered web application with controllers, services, repositories and domain models. As the system grew, business logic started to become distributed between services and infrastructure concerns. The project requires a modern architectural approach that separates responsibilities and keeps business rules independent from technical details.

## Decision
We decided to use Clean Architecture. The solution is divided into Api, Contracts, Application, Domain and Infrastructure layers.

The Domain layer contains core business entities and rules. The Application layer contains CQRS commands, queries, handlers, interfaces and specifications. The Infrastructure layer contains EF Core, ASP.NET Identity, JWT generation and repository implementations. The Api layer receives HTTP requests and maps DTOs to commands or queries.

## Consequences
The business logic is separated from infrastructure concerns. The Application layer does not depend on Infrastructure. This improves testability and maintainability, but increases the number of classes and requires more explicit mapping between layers.