using CodeExecutionWorker.Models;
using TestSystem.Core.Entity;

namespace CodeExecutionWorker.Languages;

public class CSharpRuntime : ILanguageRuntime
{
    public Language Language => Language.CSharp;
    public DockerImageReference DockerImage => new("mcr.microsoft.com/dotnet/sdk", "9.0");
    public string CodeFileName => "Program.cs";
    public string ExecutionCommand =>
        "dotnet new console --force -n app > /dev/null && mv /app/Program.cs app/Program.cs && dotnet run --project app/app.csproj";
}
