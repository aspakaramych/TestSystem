using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using TestSystem.Core.Configuration;
using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;
using TestSystem.Core.RabbitModels;

namespace TestSystem.Infrastructure.RabbitMqService;

public class RabbitMqConsumer : IHostedService, IAsyncDisposable
{
    private IConnection? _connection;
    private IChannel? _channel;
    private readonly string _hostName;
    private readonly string _queueName;
    private readonly ExecutionCallbackRegistry _executionCallbacks;
    private readonly ILogger<RabbitMqConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    
    public RabbitMqConsumer(
        IOptions<RabbitMqOptions> options,
        ExecutionCallbackRegistry executionCallbacks, 
        ILogger<RabbitMqConsumer> logger,
        IServiceScopeFactory scopeFactory)
    {
        var rabbitMqOptions = options.Value;
        _hostName = rabbitMqOptions.HostName;
        _queueName = rabbitMqOptions.ResultQueue;
        _executionCallbacks = executionCallbacks;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory() { HostName = _hostName };
         
        _connection = await factory.CreateConnectionAsync(cancellationToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
        
        await _channel.QueueDeclareAsync(queue: _queueName,
            durable: true, 
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        var eventConsumer = new AsyncEventingBasicConsumer(_channel);
        
        eventConsumer.ReceivedAsync += async (sender, eventArgs) => await HandleMessageAsync(_channel, eventArgs);

        await _channel.BasicConsumeAsync(queue: _queueName, autoAck: false, consumer: eventConsumer);
        _logger.LogInformation("RabbitMQConsumer started on {Host}, queue {Queue}", _hostName, _queueName);
    }

    private async Task HandleMessageAsync(IChannel channel, BasicDeliverEventArgs eventArgs)
    {
        var body = eventArgs.Body.ToArray();
        var message = Encoding.UTF8.GetString(body);

        try
        {
            var result = JsonSerializer.Deserialize<CodeExecutionResult>(message);
            if (result == null) throw new JsonException("Deserialization returned null");

            _logger.LogInformation("Processing result for CorrelationId: {CorrId}", result.CorrelationId);

            await UpdatePackageStatusAsync(result);
            _executionCallbacks.Complete(result);

            await channel.BasicAckAsync(eventArgs.DeliveryTag, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message: {Message}", message);
            // При ошибке сообщение не возвращается в очередь.
            await channel.BasicNackAsync(eventArgs.DeliveryTag, false, requeue: false);
        }
    }

    private async Task UpdatePackageStatusAsync(CodeExecutionResult result)
    {
        using var scope = _scopeFactory.CreateScope();
        var packageRepository = scope.ServiceProvider.GetRequiredService<IRepository<Package>>();
        var package = await packageRepository.GetByIdAsync(result.PackageId);

        if (package == null)
        {
            _logger.LogWarning("Package {Id} not found in database", result.PackageId);
            return;
        }

        package.ApplyExecutionResult(result);
        await packageRepository.UpdateAsync(package);
        _logger.LogInformation("Package {Id} updated in DB to {Status}", package.Id, package.Status);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await DisposeAsync();
    }
    
    public async ValueTask DisposeAsync()
    {
        if (_channel is { IsOpen: true }) await _channel.CloseAsync();
        if (_connection is { IsOpen: true }) await _connection.CloseAsync();
    }
}