# ADR 0002: Use CQRS with MediatR

## Status
Accepted

## Context
The system contains operations that change state, such as registration, role assignment, booking creation and marking absence. It also contains read operations, such as retrieving lecturer bookings. Keeping these operations in general-purpose services makes the application harder to extend and test.

## Decision
We decided to use CQRS with MediatR. State-changing operations are represented as commands, while read operations are represented as queries. Each command or query has its own handler.

Examples:
- RegisterCommand
- LoginCommand
- AddRoleCommand
- AssignRoleCommand
- BookingCommand
- MarkAbsentCommand
- GetLecturerBookingsQuery

## Consequences
Controllers became thinner and only map HTTP requests to commands or queries. Business logic is moved to handlers in the Application layer. The system becomes easier to test because handlers can be tested independently. The disadvantage is a larger number of files and classes.