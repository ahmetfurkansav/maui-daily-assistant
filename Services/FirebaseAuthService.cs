using System.Text;
using System.Text.Json;

namespace GorselOdev3.Services;

public class FirebaseAuthService
{
    private const string ApiKey =
        "AIzaSyBn9my5L-Y1bIKiAj_OoAmncQ1FZeEO-SU";

    private readonly HttpClient client = new HttpClient();

    public async Task<bool> Login(string email, string password)
    {
        var data = new
        {
            email = email,
            password = password,
            returnSecureToken = true
        };

        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(
            $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={ApiKey}",
            content);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> Register(string email, string password)
    {
        var data = new
        {
            email = email,
            password = password,
            returnSecureToken = true
        };

        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(
            $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={ApiKey}",
            content);

        return response.IsSuccessStatusCode;
    }
}
