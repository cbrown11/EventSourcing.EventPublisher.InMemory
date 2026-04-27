namespace EventSourcing.EventPublisher.InMemory.DependencyInjection
{
    using EventSourcing.Decorators;
    using EventSourcing.Interfaces;
    using Microsoft.Extensions.DependencyInjection;
    using Bus.InMemory.MediatR.DependencyInjection;
    using Scrutor;

    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddInMemDomainEventPublisher(this IServiceCollection services, bool PublishEventsOnly = true, object? serviceKey = null)
        {
            if (serviceKey == null)
            {
                services.AddScoped<IDomainEventPublisher, DomainEventBatchPublisher>();
            }
            else
            {
                services.AddKeyedScoped<IDomainEventPublisher, DomainEventBatchPublisher>(serviceKey);
            }
            if (PublishEventsOnly)
            {
                services.AddEventPublisherDecorateBindings(serviceKey);
            }
            return services;
        }

        public static IServiceCollection AddEventPublisherDecorateBindings(this IServiceCollection services, object? serviceKey = null)
        {
            // First, add IDomainEventPublisher service to the collection.
            // Then, decorate Decorated with the Decorator type.
            if (serviceKey == null)
            {
                services.Decorate<IDomainEventPublisher, PublisherPublishEventsOnlyDecorator>();
            }
            else
            {
                services.Decorate<IDomainEventPublisher>((inner, provider) => new PublisherPublishEventsOnlyDecorator(provider.GetRequiredKeyedService<IDomainEventPublisher>(serviceKey)));
            }
            return services;
        }
    }
}