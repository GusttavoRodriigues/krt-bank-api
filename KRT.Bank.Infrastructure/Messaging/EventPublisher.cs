using KRT.Bank.Application.Interfaces;
using KRT.Bank.Domain.Events;
using Microsoft.Extensions.Logging;
using System.Text.Json;


namespace KRT.Bank.Infrastructure.Messaging
{
    public class EventPublisher : IEventPublisher
    {
        private readonly ILogger<EventPublisher> _logger;

        public EventPublisher(ILogger<EventPublisher> logger)
        {
            _logger = logger;
        }

        public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
            where TEvent : IDomainEvent
        {
            try
            {
                // Simulação de publicação em um message broker
                var eventName = @event.GetType().Name;
                var eventData = JsonSerializer.Serialize(@event);

                _logger.LogInformation(
                    "Publicar evento {EventName} com data: {EventData}",
                    eventName,
                    eventData);

                //  implementaria a publicação real:
                // - RabbitMQ
                // - Azure Service Bus
                // - AWS SQS
                // - Kafka, etc.

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao publicar event {EventName}", typeof(TEvent).Name);
                throw;
            }
        }
    }
}
