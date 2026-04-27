# EventSourcing.EventPublisher.InMemory

CQRS can be used without event sourcing or DDD, just as these concepts work without CQRS. However there is no denying that three concepts complement each other.

This library helps implement DDD with the event sourcing pattern (often alongside CQRS). Application state is stored as a sequence of events; the current state is constructed by replaying those events.

![alt text](https://www.codeproject.com/KB/architecture/555855/CQRS.jpg)

**EventSourcing.EventPublisher.InMemory** publishes domain events in-process via **MediatR** (through `Bus.InMemory.MediatR`) after they have been persisted, for example from an `IDomainRepository`.

Reference: This is a re-implementation of Greg Young's [SimpleCQRS](https://github.com/gregoryyoung/m-r) project, arguably the de-facto sample application for CQRS, DDD & Event Sourcing.

## Package

- **EventSourcing.EventPublisher.InMemory** (NuGet)

## Package dependencies

- DomainDrivenDesign
- EventSourcing
- EventSourcing.InMemory
- Bus.InMemory.MediatR
- Polly
- Scrutor

## Introduction

`DomainEventBatchPublisher` implements `IDomainEventPublisher` and dispatches each event through MediatR with a Polly retry policy. You can publish all events or only those marked for publishing (see below).

## Events and `IPublishEvent`

When **PublishEventsOnly** is `true`, registration wraps `IDomainEventPublisher` with `PublisherPublishEventsOnlyDecorator` so only events implementing `EventSourcing.Interfaces.IPublishEvent` are published.

Each domain event you want to publish in that mode should implement `IPublishEvent`, for example:

```csharp
public class BenchmarkAnalyticRequested : DomainEvent, MediatR.INotification, IPublishEvent
{
    public string BenchmarkId { get; set; }
    public DateOnly ValidationDate { get; set; }

    public BenchmarkAnalyticRequested() { }

    public BenchmarkAnalyticRequested(IAuditInfo auditInfo, string benchmarkAnalyticId, string benchmarkId, DateOnly validationDate, DateTime? timeStamp = null)
        : base(auditInfo, benchmarkAnalyticId, timeStamp)
    {
        BenchmarkId = benchmarkId;
        ValidationDate = validationDate;
    }
}
```

## Dependency injection

Register the in-memory publisher (optionally restrict to `IPublishEvent` only):

```csharp
services.AddInMemDomainEventPublisher(PublishEventsOnly: true);
```

`AddInMemDomainEventPublisher` lives in namespace `EventSourcing.EventPublisher.InMemory.DependencyInjection`.

## Tests

```bash
dotnet test
```

Unit tests live in **EventSourcing.EventPublisher.InMemory.Tests** under `tests/EventSourcing.EventPublisher.InMemory/`.
