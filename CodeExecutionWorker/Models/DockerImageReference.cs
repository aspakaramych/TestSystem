namespace CodeExecutionWorker.Models;

public readonly record struct DockerImageReference
{
    public const string DefaultTag = "latest";

    public string Repository { get; }
    public string Tag { get; }
    public string FullName => $"{Repository}:{Tag}";

    public DockerImageReference(string repository, string tag = DefaultTag)
    {
        if (string.IsNullOrWhiteSpace(repository))
        {
            throw new ArgumentException("Docker image repository cannot be empty.", nameof(repository));
        }

        Repository = repository;
        Tag = string.IsNullOrWhiteSpace(tag) ? DefaultTag : tag;
    }

    public static DockerImageReference Parse(string image)
    {
        if (string.IsNullOrWhiteSpace(image))
        {
            throw new ArgumentException("Docker image cannot be empty.", nameof(image));
        }

        var separatorIndex = image.LastIndexOf(':');
        if (separatorIndex <= 0 || separatorIndex == image.Length - 1)
        {
            return new DockerImageReference(image, DefaultTag);
        }

        return new DockerImageReference(
            image[..separatorIndex],
            image[(separatorIndex + 1)..]);
    }

    public override string ToString() => FullName;
}
