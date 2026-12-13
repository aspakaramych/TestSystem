namespace TestSystem.Core.Configuration;

public class PaginationOptions
{
    public const string SectionName = "Pagination";

    public int DefaultPage { get; set; } = 1;
    public int DefaultPageSize { get; set; } = 10;
}
