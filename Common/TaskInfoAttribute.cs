using System;

namespace CSharpPracticum.Common;

[AttributeUsage(AttributeTargets.Class)]
public class TaskInfoAttribute : Attribute
{
    public string Title { get; }
    public string Description { get; }
    public string[] Requirements { get; }

    public TaskInfoAttribute(string title, string description, params string[] requirements)
    {
        Title = title;
        Description = description;
        Requirements = requirements;
    }
}

