# Mediaspot Backend - AI Agent Instructions

## Architecture Overview

This is a **Clean Architecture** .NET 8 media processing system implementing **DDD**, **CQRS**, and **Event-Driven Architecture**:

- **Domain Layer** (`Mediaspot.Domain`): Aggregates (`Asset`, `TranscodeJob`), Value Objects, Domain Events
- **Application Layer** (`Mediaspot.Application`): Commands/Queries (MediatR), Event Handlers, Repositories
- **Infrastructure Layer** (`Mediaspot.Infrastructure`): EF Core persistence, DI container setup
- **API Layer** (`Mediaspot.Api`): Minimal APIs, DTOs, endpoint definitions
- **Worker** (`Mediaspot.Worker`): Background processing (placeholder)

## Domain Model Patterns

### Aggregate Root Pattern

All entities inherit from `AggregateRoot` which manages domain events:

```csharp
public sealed class Asset : AggregateRoot
{
    public void UpdateMetadata(Metadata metadata) {
        // Business logic validation
        Metadata = metadata;
        Raise(new MetadataUpdated(Id)); // Domain event
    }
}
```

### Value Objects

Use record types for immutable value objects: `Metadata`, `FilePath`, `Duration`, `MediaFileId`

### Domain Events

Implement `IDomainEvent` interface and auto-publish through `UnitOfWork.SaveChangesAsync()`

## CQRS Implementation

### Commands (Write Operations)

- Structure: `Commands/{Operation}/{OperationCommand.cs}` and `{OperationHandler.cs}`
- Always return either `Guid` (for creates) or `void`/`Task` (for updates)
- Include validation using FluentValidation (`CreateAssetValidator`)

### Queries (Read Operations)

- Structure: `Queries/{Operation}/{OperationQuery.cs}` and `{OperationHandler.cs}`
- Return domain entities directly (no separate DTOs in Application layer)

### Example Command Structure:

```csharp
public sealed record CreateAssetCommand(string ExternalId, string Title, string? Description, string? Language) : IRequest<Guid>;

public sealed class CreateAssetHandler(IAssetRepository repo, IUnitOfWork uow) : IRequestHandler<CreateAssetCommand, Guid>
{
    public async Task<Guid> Handle(CreateAssetCommand request, CancellationToken ct)
    {
        // 1. Validation/Business rules
        // 2. Create domain object
        // 3. Repository operations
        // 4. SaveChanges (triggers domain events)
        return entity.Id;
    }
}
```

## Essential Conventions

### Repository Pattern

- Interfaces in `Application.Common`, implementations in `Infrastructure.Persistence`
- Use `Task<Entity?>` for Get operations (nullable return)
- Always check for null and throw `KeyNotFoundException` in handlers

### Unit of Work Pattern

- `UnitOfWork.SaveChangesAsync()` handles both persistence AND domain event publishing
- Always call `SaveChangesAsync()` after repository operations

### Domain Events Flow

1. Aggregate raises events via `Raise(new EventName(...))`
2. `UnitOfWork` collects events from tracked entities
3. Events auto-published via MediatR after `SaveChangesAsync()`
4. Event handlers implement `INotificationHandler<TEvent>`

### API Layer Patterns

- Use Minimal APIs with `ISender` dependency injection
- DTOs only at API boundary (`Mediaspot.Api.DTOs`)
- Map route parameters to command/query objects directly
- Consistent response patterns: `Results.Ok()`, `Results.Created()`, `Results.NoContent()`

## Build & Test Commands

```powershell
# Build solution
dotnet build

# Run API (auto-opens Swagger)
dotnet run --project src/Mediaspot.Api

# Run all tests
dotnet test

# Run specific test project
dotnet test tests/Mediaspot.UnitTests
```

## Testing Patterns

- **Unit Tests**: Mock repositories and UoW, use Shouldly assertions
- **Domain Tests**: Test aggregate behavior and domain events directly
- **Handler Tests**: Test command/query handlers with mocked dependencies
- All tests follow pattern: Arrange → Act → Assert + Verify mocks

### Test Structure Example:

```csharp
[Fact]
public async Task Handle_Should_Create_Asset_When_ExternalId_Is_Unique()
{
    // Arrange - Setup mocks
    var repo = new Mock<IAssetRepository>();
    repo.Setup(r => r.GetByExternalIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Asset?)null);

    // Act - Execute handler
    var id = await handler.Handle(cmd, CancellationToken.None);

    // Assert - Verify results and mock calls
    id.ShouldNotBe(Guid.Empty);
    repo.Verify(r => r.AddAsync(It.IsAny<Asset>(), It.IsAny<CancellationToken>()), Times.Once);
}
```

## Critical Business Rules

- **Asset.ExternalId must be unique** (enforced in `CreateAssetHandler`)
- **Cannot archive Asset with active TranscodeJobs** (checked via `hasActiveJobs` function)
- **Asset.Metadata.Title cannot be empty** (domain invariant)
- **MediaFiles belong to Assets** (aggregate boundary)

## Database Configuration

- Uses **Entity Framework Core** with **InMemory provider** for development
- Configured in `MediaspotDbContext` with owned entities for Value Objects
- Database auto-created on startup via `EnsureCreated()`

## Extension Points

When adding new features:

1. **New Aggregates**: Follow `Asset` pattern with events and business rules
2. **New Operations**: Add Command/Query + Handler + Tests
3. **New Events**: Implement `IDomainEvent` + Handler in `Application.Events`
4. **API Endpoints**: Add to `Program.cs` following existing patterns

This system prioritizes **domain-driven design** with clear separation of concerns and testability.
