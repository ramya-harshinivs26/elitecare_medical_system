using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

class Program {
    static async Task Main() {
        var client = new HttpClient();
        client.BaseAddress = new Uri(""https://localhost:7182/"");
        var loginResponse = await client.PostAsJsonAsync(""api/auth/login"", new { Email = ""kavithak@kmch.com"", Password = ""Hospital@123"" });
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<JsonElement>();
        var token = loginResult.GetProperty(""token"").GetString();
        
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(""Bearer"", token);
        var response = await client.GetAsync(""api/claims/my-claims"");
        var content = await response.Content.ReadAsStringAsync();
        Console.WriteLine(content);
    }
}
