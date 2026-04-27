using DomainDrivenDesign;
using EventSourcing.Interfaces;
using MediatR;

namespace EventSourcing.EventPublisher.InMemory.TestObjects;

public sealed class TestEventInMem : DomainEvent, IPublishEvent, INotification
{
}
