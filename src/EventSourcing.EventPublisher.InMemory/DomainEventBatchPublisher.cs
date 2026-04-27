namespace EventSourcing.EventPublisher.InMemory
{
    using DomainDrivenDesign.Interfaces;
    using EventSourcing.Interfaces;
    using MediatR;
    using Microsoft.Extensions.DependencyInjection;
    using Polly;
    using Polly.Retry;

    public class DomainEventBatchPublisher : Bus.InMemory.MediatR.MemoryBaseClass, IDomainEventPublisher
    {
        int maxRetryCount = 5;
        AsyncRetryPolicy retryPolicy;

        public DomainEventBatchPublisher(IServiceScopeFactory serviceScopeFactory) : base(serviceScopeFactory)
        {
             retryPolicy = Policy
                        .Handle<System.Exception>()           // Specify the type of exception to handle
                        .WaitAndRetryAsync(maxRetryCount, retryAttempt =>
                            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))); // Exponential backoff 
        }

        public async Task PublishAsync<T>(string aggregate, IEnumerable<T> events, CancellationToken token = default) where T : IDomainEvent
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                foreach (var @event in events)
                {
                    await retryPolicy.ExecuteAsync(async () => await mediator.Publish((INotification)@event, token));
                }
            }
        }
    }
}