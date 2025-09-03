using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
    }

    public async Task<User[]> GetUsersAsync()
    {
        var response = await _httpClient.GetStringAsync("users");
        return JsonConvert.DeserializeObject<User[]>(response);
    }

    public async Task<Post[]> GetPostsByUserIdAsync(int userId)
    {
        var response = await _httpClient.GetStringAsync($"posts?userId={userId}");
        return JsonConvert.DeserializeObject<Post[]>(response);
    }
}