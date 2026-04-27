using EventSourcing.EventPublisher.InMemory.TestObjects;
using MediatR;

namespace EventSourcing.EventPublisher.InMemory;

public sealed class TestEventInMemHandler : INotificationHandler<TestEventInMem>
{
    public static int ReceivedCount;

    public Task Handle(TestEventInMem notification, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref ReceivedCount);
        return Task.CompletedTask;
    }
}
