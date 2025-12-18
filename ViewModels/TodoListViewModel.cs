using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoList.Models;

namespace TodoList.ViewModels;

public partial class TodoListViewModel : ObservableObject
{
    [ObservableProperty]
    private string newTaskTitle = string.Empty;

    public ObservableCollection<TodoItem> Tasks { get; } = new();

    public TodoListViewModel()
    {
        Tasks.Add(new TodoItem { Title = "Demo preparations" });
        Tasks.Add(new TodoItem { Title = "Finish project report" });
        Tasks.Add(new TodoItem { Title = "Prepare presentation" });
        Tasks.Add(new TodoItem { Title = "Review code" });
    }

    [RelayCommand]
    private void AddTask()
    {
        if (!string.IsNullOrWhiteSpace(NewTaskTitle))
        {
            Tasks.Add(new TodoItem { Title = NewTaskTitle });
            NewTaskTitle = string.Empty;
        }
    }

    [RelayCommand]

    private void MarkComplete()
    {
        var completed = Tasks.Where(t => t.IsSelected).ToList();
        foreach (var task in completed)
        {
            Tasks.Remove(task);
        }
    }

    [RelayCommand]
    private async Task OnAppLinkButtonClicked()
    {
        // LogWriter.LogWrite("MenuView: OnAppLinkButtonClicked(object sender, EventArgs e)");
#if ANDROID
        try
        {
            var context = Android.App.Application.Context;
            var intent = context.PackageManager.GetLaunchIntentForPackage("ensemble.Step2Fit");

            if (intent != null)
            {
                System.Diagnostics.Debug.WriteLine("Got launch intent from package manager");
                intent.AddFlags(Android.Content.ActivityFlags.NewTask);
                context.StartActivity(intent);
                return;
            }

            System.Diagnostics.Debug.WriteLine("Launch intent was null, trying direct MainActivity launch");
            var directIntent = new Android.Content.Intent();
            directIntent.SetComponent(new Android.Content.ComponentName("ensemble.Step2Fit", "ensemble.Step2Fit.MainActivity"));
            directIntent.AddFlags(Android.Content.ActivityFlags.NewTask);
            context.StartActivity(directIntent);
            System.Diagnostics.Debug.WriteLine("Successfully launched MainActivity directly");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to launch app: {ex.Message}");
            await Launcher.Default.OpenAsync("https://play.google.com/store/apps/details?id=ensemble.Step2Fit");
        }
#elif IOS
            var urlScheme = "step2fit://"; // replace with actual scheme

            if (await Launcher.Default.CanOpenAsync(urlScheme))
            {
                await Launcher.Default.OpenAsync(urlScheme);
            }
            else
            {
                await Launcher.Default.OpenAsync("https://apps.apple.com/us/app/step2fit/id1495814874");
            }
#endif
    }
}