namespace TodoList.Views;

public partial class TodoList : ContentPage
{
    public TodoList()
    {
        InitializeComponent();
        BindingContext = new ViewModels.TodoListViewModel();
    }
}