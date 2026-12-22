namespace CodeExecutionWorker.Languages;

public class CSharpRuntime : ILanguageRuntime
{
    public string Language => "csharp";
    public string DockerImage => "mcr.microsoft.com/dotnet/sdk:9.0";
    public string CodeFileName => "Program.cs";
    public string ExecutionCommand =>
        "dotnet new console --force -n app > /dev/null && mv /app/Program.cs app/Program.cs && dotnet run --project app/app.csproj";
}
