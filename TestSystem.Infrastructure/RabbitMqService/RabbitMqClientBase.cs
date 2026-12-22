using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;

namespace TestSystem.Infrastructure.RabbitMqService;

public abstract class RabbitMqClientBase : IHostedService, IAsyncDisposable
{
    private IConnection? _connection;
    private IChannel? _channel;

    protected string HostName { get; }
    protected string QueueName { get; }
    protected IChannel? Channel => _channel;

    protected RabbitMqClientBase(string hostName, string queueName)
    {
        HostName = hostName;
        QueueName = queueName;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory { HostName = HostName };
        _connection = await factory.CreateConnectionAsync(cancellationToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await _channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await OnStartedAsync(_channel, cancellationToken);
    }

    protected abstract Task OnStartedAsync(IChannel channel, CancellationToken cancellationToken);

    public virtual async Task StopAsync(CancellationToken cancellationToken)
    {
        await DisposeAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is { IsOpen: true }) await _channel.CloseAsync();
        if (_connection is { IsOpen: true }) await _connection.CloseAsync();
    }
}
