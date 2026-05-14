# ADR 0004: Use Ardalis.Specification for Filtering

## Status
Accepted

## Context
The system needs filtering and sorting when retrieving lecturer consultation bookings. The bookings must be filtered by lecturer and sorted by priority, consultation date and duration. Keeping this logic directly in repositories makes repositories harder to maintain and reuse.

## Decision
We decided to use Ardalis.Specification. Filtering and sorting rules are encapsulated in specification objects. The LecturerBookingsByPrioritySpecification is used to retrieve consultations for a specific lecturer ordered by priority.

## Consequences
Filtering logic is separated from repository implementation. Specifications can be reused and tested independently. Repository methods become more generic through ListAsync(ISpecification<T>). This adds one extra abstraction but improves maintainability.