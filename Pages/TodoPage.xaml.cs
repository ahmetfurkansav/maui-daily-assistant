using GorselOdev3.Models;
using GorselOdev3.Services;

namespace GorselOdev3.Pages;

public partial class TodoPage : ContentPage
{
    TodoFirebaseService service = new TodoFirebaseService();

    public TodoPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        todoList.ItemsSource = await service.GetTodos();
    }

    async void AddTodo(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(todoEntry.Text))
            return;

        await service.AddTodo(todoEntry.Text);
        todoEntry.Text = "";
        todoList.ItemsSource = await service.GetTodos();
    }

    async void DeleteTodo(object sender, EventArgs e)
    {
        var button = sender as Button;
        var todo = button.BindingContext as TodoItem;

        await service.DeleteTodo(todo.id);
        todoList.ItemsSource = await service.GetTodos();
    }
}
