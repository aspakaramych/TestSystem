using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using CodeExecutionWorker.Configuration;
using Microsoft.Extensions.Options;

namespace CodeExecutionWorker;
public class CodeExecutionBackgroundService : BackgroundService
{
    private readonly RabbitMqPublisher _publisher; 
    private readonly DockerService _dockerService;
    private readonly ILogger<CodeExecutionBackgroundService> _logger;
    private readonly string _hostName;
    private readonly string _requestQueue;
    
    private IConnection? _connection;
    private IChannel? _channel;

    public CodeExecutionBackgroundService(
        IOptions<RabbitMqOptions> options, 
        RabbitMqPublisher publisher, 
        DockerService dockerService, 
        ILogger<CodeExecutionBackgroundService> logger)
    {
        _publisher = publisher;
        _dockerService = dockerService;
        _logger = logger;
        
        var rabbitMqOptions = options.Value;
        _hostName = rabbitMqOptions.HostName;
        _requestQueue = rabbitMqOptions.RequestQueue;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await StartConsumingAsync(stoppingToken);

            _logger.LogInformation("Worker started. Listening to queue: {Queue}", _requestQueue);
            
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Worker is stopping...");
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Fatal error in RabbitMQ Worker");
        }
    }

    private async Task StartConsumingAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory { HostName = _hostName };

        _connection = await factory.CreateConnectionAsync(stoppingToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _channel.QueueDeclareAsync(
            queue: _requestQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        // Сообщения берутся по одному: следующее не обрабатывается, пока текущее не подтверждено.
        await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (sender, eventArgs) => await HandleMessageAsync(_channel, eventArgs, stoppingToken);

        await _channel.BasicConsumeAsync(queue: _requestQueue, autoAck: false, consumer: consumer, cancellationToken: stoppingToken);
    }

    private async Task HandleMessageAsync(IChannel channel, BasicDeliverEventArgs eventArgs, CancellationToken stoppingToken)
    {
        var body = eventArgs.Body.ToArray();
        var json = Encoding.UTF8.GetString(body);

        try
        {
            _logger.LogInformation("Received task from RabbitMQ");

            await ProcessTaskAsync(json);

            await channel.BasicAckAsync(eventArgs.DeliveryTag, false, stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing task from RabbitMQ");
            // При ошибке сообщение возвращается в очередь и будет обработано повторно.
            await channel.BasicNackAsync(eventArgs.DeliveryTag, false, requeue: true, stoppingToken);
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

    public override async void Dispose()
    {
        if (_channel != null) await _channel.CloseAsync();
        if (_connection != null) await _connection.CloseAsync();
        base.Dispose();
    }
}