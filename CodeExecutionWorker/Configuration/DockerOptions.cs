namespace CodeExecutionWorker.Configuration;

public class DockerOptions
{
    public const string SectionName = "Docker";

    /// <summary>Адрес Docker API, через который воркер управляет контейнерами.</summary>
    public string SocketPath { get; set; } = "unix:///var/run/docker.sock";
    /// <summary>Сеть контейнера с решением. Значение "none" полностью отключает ему доступ к сети.</summary>
    public string NetworkMode { get; set; } = "none";
    /// <summary>Максимальный объём памяти контейнера, байт.</summary>
    public long MemoryLimitBytes { get; set; } = 256 * 1024 * 1024;
    /// <summary>Квота процессорного времени в микросекундах. Docker считает её от периода 100 000 мкс, поэтому 10 000 — это 10% одного ядра.</summary>
    public long CpuQuota { get; set; } = 10000;
    /// <summary>Сколько тестов одного решения выполняются одновременно.</summary>
    public int MaxConcurrentTests { get; set; } = 5;
}
