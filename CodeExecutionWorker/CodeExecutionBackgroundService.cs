using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using TestSystem.Core.Configuration;
using TestSystem.Core.Interfaces;
using TestSystem.Core.RabbitModels;
using TestSystem.Infrastructure.RabbitMqService;

namespace CodeExecutionWorker;

public class CodeExecutionBackgroundService : RabbitMqClientBase
{
    private readonly IMessagePublisher _publisher; 
    private readonly DockerService _dockerService;
    private readonly ILogger<CodeExecutionBackgroundService> _logger;

    public CodeExecutionBackgroundService(
        IOptions<RabbitMqOptions> options, 
        IMessagePublisher publisher, 
        DockerService dockerService, 
        ILogger<CodeExecutionBackgroundService> logger)
        : base(options.Value.HostName, options.Value.RequestQueue)
    {
        _publisher = publisher;
        _dockerService = dockerService;
        _logger = logger;
    }

    protected override async Task OnStartedAsync(IChannel channel, CancellationToken cancellationToken)
    {
        // Сообщения берутся по одному: следующее не обрабатывается, пока текущее не подтверждено.
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (sender, eventArgs) => await HandleMessageAsync(channel, eventArgs);

        await channel.BasicConsumeAsync(queue: QueueName, autoAck: false, consumer: consumer, cancellationToken: cancellationToken);

        _logger.LogInformation("Worker started. Listening to queue: {Queue}", QueueName);
    }

    private async Task HandleMessageAsync(IChannel channel, BasicDeliverEventArgs eventArgs)
    {
        var body = eventArgs.Body.ToArray();
        var json = Encoding.UTF8.GetString(body);

        try
        {
            _logger.LogInformation("Received task from RabbitMQ");

            await ProcessTaskAsync(json);

            await channel.BasicAckAsync(eventArgs.DeliveryTag, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing task from RabbitMQ");
            // При ошибке сообщение возвращается в очередь и будет обработано повторно.
            await channel.BasicNackAsync(eventArgs.DeliveryTag, false, requeue: true);
        }
    }

    private async Task ProcessTaskAsync(string json)
    {
        var request = JsonSerializer.Deserialize<CodeExecutionRequest>(json);
        if (request == null) return;

        _logger.LogInformation("Executing code for PackageId: {Id}", request.PackageId);
        
        var result = await _dockerService.ExecuteCodeAsync(request);

        await _publisher.PublishAsync(result);   
    }
}