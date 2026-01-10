using System.Text;
using System.Text.Json;
using GorselOdev3.Models;

namespace GorselOdev3.Services;

public class TodoFirebaseService
{
    private const string DatabaseUrl =
    "https://bsm322odev3-ef963-default-rtdb.firebaseio.com/";

    HttpClient client = new HttpClient();

    public async Task<List<TodoItem>> GetTodos()
    {
        var response = await client.GetStringAsync(
            $"{DatabaseUrl}todos.json");

        if (string.IsNullOrEmpty(response) || response == "null")
            return new List<TodoItem>();

        var dict = JsonSerializer.Deserialize<
            Dictionary<string, TodoItem>>(response);

        var list = new List<TodoItem>();

        foreach (var item in dict)
        {
            item.Value.id = item.Key;
            list.Add(item.Value);
        }

        return list;
    }

    public async Task AddTodo(string title)
    {
        var todo = new TodoItem
        {
            title = title,
            isDone = false
        };

        var json = JsonSerializer.Serialize(todo);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        await client.PostAsync(
            $"{DatabaseUrl}todos.json", content);
    }

    public async Task DeleteTodo(string id)
    {
        await client.DeleteAsync(
            $"{DatabaseUrl}todos/{id}.json");
    }
}
