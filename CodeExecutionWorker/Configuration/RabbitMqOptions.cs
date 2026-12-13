namespace CodeExecutionWorker.Configuration;

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMQ";

    public string HostName { get; set; } = "rabbitmq";
    public string RequestQueue { get; set; } = "code_execution_requests";
    public string ResultQueue { get; set; } = "code_execution_results";
}
