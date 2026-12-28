using CodeExecutionWorker.Models;
using TestSystem.Core.Entity;

namespace CodeExecutionWorker.Languages;

public class CppRuntime : ILanguageRuntime
{
    public Language Language => Language.Cpp;
    public DockerImageReference DockerImage => new("gcc", "latest");
    public string CodeFileName => "main.cpp";
    public string ExecutionCommand => "g++ /app/main.cpp -o main && ./main";
}
