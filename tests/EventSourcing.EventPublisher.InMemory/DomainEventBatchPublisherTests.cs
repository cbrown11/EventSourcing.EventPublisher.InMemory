using EventSourcing.EventPublisher.InMemory.DependencyInjection;
using EventSourcing.EventPublisher.InMemory.TestObjects;
using EventSourcing.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace EventSourcing.EventPublisher.InMemory;

[TestClass]
public sealed class DomainEventBatchPublisherTests
{
    [TestInitialize]
    public void Init() => TestEventInMemHandler.ReceivedCount = 0;

    [TestMethod]
    public async Task PublishAsync_publishes_each_event_via_mediator()
    {
        var services = new ServiceCollection();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TestEventInMemHandler).Assembly));
        services.AddInMemDomainEventPublisher(PublishEventsOnly: false);

        await using var provider = services.BuildServiceProvider();
        var publisher = provider.GetRequiredService<IDomainEventPublisher>();

        await publisher.PublishAsync(
            "agg",
            new TestEventInMem[] { new(), new() });

        Assert.AreEqual(2, TestEventInMemHandler.ReceivedCount);
    }
}
