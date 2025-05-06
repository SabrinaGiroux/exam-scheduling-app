using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using DawsonExamScheduler.ViewModels;

namespace DawsonExamScheduler;

public class ViewLocator : IDataTemplate
{

    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);

        //
        Console.WriteLine($"ViewLocator trying to resolve: {name}");

        var type = Type.GetType(name);

        if (type != null)
        {
            return (Control)Activator.CreateInstance(type)!;
        }
        //
        Console.WriteLine($"ViewLocator: Could not resolve type for {name}");
        return new TextBlock { Text = "Not Found: " + name };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}
