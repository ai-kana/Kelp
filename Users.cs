using Newtonsoft.Json;

public class Account
{
    public readonly string AccountId;
    public readonly string DisplayName;
    public readonly string UserHash;
    public readonly string SessionId;

    public Account(string accountId, string displayName, string userHash, string sessionId)
    {
        AccountId = accountId;
        DisplayName = displayName;
        UserHash = userHash;
        SessionId = sessionId;
    }
}

public static class User
{
    private class UserResponse
    {
        public string id = null!;
        public string userId = null!;
        public string displayName = null!;
        public string suffix = null!;
    }

    private static async Task<UserResponse> GetUser(string userId, string accessToken)
    {
        string url = $"{JagexApi.Api}/users/{userId}/displayName";
        using HttpClient client = new();
        using HttpRequestMessage request = new(HttpMethod.Get, url);
        request.Headers.Add("Authorization", $"Bearer {accessToken}");
        HttpResponseMessage message = await client.SendAsync(request);
        string messageString = await message.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<UserResponse>(messageString) 
            ?? throw new();
    }

    private class AccountResponse
    {
        public string accountId = null!;
        public string displayName = null!;
        public string userHash = null!;
    }

    private static async Task<AccountResponse[]> GetUserAccountsAsync(string sessionId)
    {
        string url = $"{JagexApi.Auth_api}/accounts";
        using HttpClient client = new();
        using HttpRequestMessage request = new(HttpMethod.Get, url);
        request.Headers.Add("Accept", "application/json");
        request.Headers.Add("Authorization", $"Bearer {sessionId}");
        HttpResponseMessage response = await client.SendAsync(request);
        string message = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<AccountResponse[]>(message) 
            ?? throw new();
    }

    private static async Task<List<Account>> GetAccountsAsync(string sessionId)
    {
        AccountResponse[] responses = await User.GetUserAccountsAsync(sessionId);
        List<Account> accounts = new();
        foreach (AccountResponse response in responses)
        {
            accounts.Add(new(response.accountId!, response.displayName!, response.userHash!, sessionId));
        }

        return accounts;
    }

    public static async Task<List<Account>> GetAllAccountsAsync(SessionIdCache cache)
    {
        List<Account> accounts = new();
        foreach (string sessionId in cache.GetEnumerator())
        {
            accounts.AddRange(await GetAccountsAsync(sessionId));
        }

        return accounts;
    }
}
