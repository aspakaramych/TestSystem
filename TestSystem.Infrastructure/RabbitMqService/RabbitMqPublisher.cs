using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using TestSystem.Core.Configuration;
using TestSystem.Core.Interfaces;

namespace TestSystem.Infrastructure.RabbitMqService;

public class RabbitMqPublisher : RabbitMqClientBase, IMessagePublisher
{
    private readonly ILogger<RabbitMqPublisher> _logger;
    
    public RabbitMqPublisher(IOptions<RabbitMqOptions> options, ILogger<RabbitMqPublisher> logger)
        : this(options.Value.HostName, options.Value.RequestQueue, logger)
    {
    }

    public RabbitMqPublisher(string hostName, string defaultQueue, ILogger<RabbitMqPublisher> logger)
        : base(hostName, defaultQueue)
    {
        _logger = logger;
    }

    protected override Task OnStartedAsync(IChannel channel, CancellationToken cancellationToken)
    {
        _logger.LogInformation("RabbitMQPublisher started. Host: {Host}, Queue: {Queue}", HostName, QueueName);
        return Task.CompletedTask;
    }
    
    public async Task PublishAsync<T>(T message, string? routingKey = null)
    {
        if (Channel == null || !Channel.IsOpen)
        {
            _logger.LogError("RabbitMQ channel is not open. Cannot publish message.");
            throw new InvalidOperationException("Channel is closed");
        }

        var targetQueue = routingKey ?? QueueName;
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);
        
        var properties = new BasicProperties { DeliveryMode = DeliveryModes.Persistent };

        await Channel.BasicPublishAsync(
            exchange: string.Empty, 
            routingKey: targetQueue, 
            mandatory: true, 
            basicProperties: properties, 
            body: body);

        _logger.LogInformation("Published message to {Queue}: {Content}", targetQueue, json);
    }
    
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Shutting down RabbitMQPublisher...");
        await base.StopAsync(cancellationToken);
    }
}