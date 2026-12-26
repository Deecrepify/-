using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(35)]
public sealed class Task35_GitScenario : ITask
{
    public string Title => "Git: .gitignore, .editorconfig, PR, Conventional Commits, rebase";
    public string Description => "Продвинутый git-сценарий";
    public string[] Requirements => new[] { "Conventional Commits", "PR", "rebase -i HEAD~3" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 35");
    }
}
