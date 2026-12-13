namespace CodeExecutionWorker.Configuration;

public class DockerOptions
{
    public const string SectionName = "Docker";

    public string SocketPath { get; set; } = "unix:///var/run/docker.sock";
    public string NetworkMode { get; set; } = "none";
    public long MemoryLimitBytes { get; set; } = 256 * 1024 * 1024;
    public long CpuQuota { get; set; } = 10000;
    public int MaxConcurrentTests { get; set; } = 5;
}
