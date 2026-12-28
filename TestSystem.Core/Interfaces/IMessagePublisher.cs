namespace TestSystem.Core.Interfaces;

public interface IMessagePublisher
{
    Task PublishAsync<T>(T message, string? routingKey = null);
}
