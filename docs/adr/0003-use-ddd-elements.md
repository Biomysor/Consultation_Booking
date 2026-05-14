# ADR 0003: Use DDD Elements

## Status
Accepted

## Context
The domain of the system includes business concepts such as Student, Lecturer, Consultation, ConsultationSlot, booking priority and absence penalty. These concepts contain behavior, not only data. In the previous implementation, some business logic was located in services.

## Decision
We introduced DDD elements into the Domain layer. Base classes Entity, AggregateRoot and ValueObject were added. Consultation is modeled as an aggregate root because it represents the main booking process. Domain methods such as MarkAbsent, ApplyPenalty, Cancel and Complete were added to domain entities.

## Consequences
Business rules are closer to the domain model. Application handlers coordinate use cases, while domain entities protect their own invariants. This improves readability and better expresses the business logic. Some EF Core configuration may require additional setup because of private setters and factory methods.