using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

file class OAuthTokens
{
    public readonly string UserId;
    public readonly string AccessToken;
    public readonly string RefreshToken;
    public readonly string IdToken;
    public readonly string SessionId;

    public OAuthTokens(
        string userId,
        string accessToken,
        string refreshToken,
        string idToken,
        string sessionId)
    {
        UserId = userId;
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        IdToken = idToken;
        SessionId = sessionId;
    }
}

public class OAuth
{
    private unsafe static string RandomVerifier()
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        const int randomLength = 43;
        uint* random = stackalloc uint[randomLength];
        Random.Shared.NextBytes(new Span<byte>(random, randomLength * sizeof(uint)));

        Span<char> final = stackalloc char[randomLength];
        for (int i = 0; i < randomLength; i++)
        {
            int index = (int)(random[i] % alphabet.Length);
            final[i] = alphabet[index];
        }

        return new(final);
    }

    private static string RandomState()
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        int length = alphabet.Length - 1;

        const int stateLength = 12;
        Span<byte> bytes = stackalloc byte[stateLength];
        Random.Shared.NextBytes(bytes);

        Span<char> final = stackalloc char[stateLength];
        for (int i = 0; i < stateLength; i++)
        {
            int index = (int)Math.Round((bytes[i] * length) / 255f);
            final[i] = alphabet[index];
        }

        return new(final);
    }


    private static void OpenInBrowser(string url)
    {
        Process.Start("firefox", $"--new-tab \"{url}\"");
    }

    private string Verifier = null!;
    private async Task<string> SignInStep(string origin, string redirect, string clientId)
    {
        string state = RandomState();
        string verifier = RandomVerifier();
        byte[] verifierData = Encoding.UTF8.GetBytes(verifier);
        byte[] digested = await SHA256.HashDataAsync(new MemoryStream(verifierData));
        string codeChallenge =
            System.Convert.ToBase64String(digested)
            .Replace('+', '-')
            .Replace('/', '_')
            .Replace("\n", "")
            .Replace("=", "")
            .Replace("$", "");

        StringBuilder parameters = new();
        parameters.Append("auth_method=&");
        parameters.Append("login_type=&");
        parameters.Append("flow=launcher&");
        parameters.Append("response_type=code&");
        parameters.Append($"client_id={JagexApi.ClientId}&");
        parameters.Append($"redirect_uri={JagexApi.Redirect}&");
        parameters.Append($"code_challenge={codeChallenge}&");
        parameters.Append($"code_challenge_method=S256&");
        parameters.Append($"prompt=login&");
        parameters.Append($"scope=openid+offline+gamesso.token.create+user.profile.read&");
        parameters.Append($"state={state}");

        string loginUrl = $"{origin}/oauth2/auth?{parameters.ToString()}";
        Verifier = verifier;

        OpenInBrowser(loginUrl);

        await Task.Delay(1000);
        Console.WriteLine("Paste redirected URL");
        string codeUrl = Console.ReadLine() ?? throw new();

        int codeStart = codeUrl.IndexOf("code=") + 5;
        int codeEnd = codeUrl.IndexOf('&', codeStart);
        return codeUrl.Substring(codeStart, codeEnd - codeStart);
    }

    private async Task<string> ConsentStep(string id_token)
    {
        string nonce = Guid.NewGuid().ToString().Replace("-", string.Empty);
        string state = RandomState();
        StringBuilder parameters = new();
        parameters.Append($"id_token_hint={id_token}&");
        parameters.Append($"nonce={nonce}&");
        parameters.Append($"prompt=consent&");
        parameters.Append($"redirect_uri=http://localhost&");
        parameters.Append($"response_type=id_token code&");
        parameters.Append($"state={state}&");
        parameters.Append($"client_id=1fddee4e-b100-4f4e-b2b0-097f9088f9d2&");
        parameters.Append($"scope=openid offline");
        string consentUrl = $"{JagexApi.Origin}/oauth2/auth?{parameters.ToString()}";
        OpenInBrowser(consentUrl);
        await Task.Delay(1000);

        Console.WriteLine("Enter consent redirect URL");
        string url = Console.ReadLine() ?? throw new();
        int idTokenStart = url.IndexOf("id_token=") + 9;
        int idTokenEnd = url.IndexOf('&', idTokenStart);
        string idToken = url.Substring(idTokenStart, idTokenEnd - idTokenStart);
        return idToken;
    }

    private class SessionIdReturn
    {
        public string sessionId = null!;
    }

    private static async Task<string> GetSessionId(string token)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, $"{JagexApi.Auth_api}/sessions");
        request.Headers.Add("Accept", "application/json");
        request.Content = new StringContent(JsonConvert.SerializeObject(new {idToken = token}));
        request.Content.Headers.ContentType = new("application/json");

        using HttpClient client = new();
        using HttpResponseMessage message = await client.SendAsync(request);
        if (!message.IsSuccessStatusCode)
        {
            Console.WriteLine($"Failed to get session id status: {message.StatusCode}");
            throw new();
        }

        string sessionJson = await message.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<SessionIdReturn>(sessionJson)?.sessionId ?? throw new();
    }

    private class GetAuthTokenResponse
    {
        public string access_token = null!;
        public int expires_in = 0;
        public string id_token = null!;
        public string refresh_token = null!;
        public string scope = null!;
        public string token_type = null!;
        [JsonProperty("sub")]
        public string user_id = null!;
    }

    private async Task<GetAuthTokenResponse> GetOAuthTokens(string code)
    {
        using HttpClient client = new();
        using HttpRequestMessage request = new(HttpMethod.Post, $"{JagexApi.Origin}/oauth2/token");
        StringBuilder builder = new();
        builder.Append($"grant_type=authorization_code&");
        builder.Append($"client_id={JagexApi.ClientId}&");
        builder.Append($"code={code}&");
        builder.Append($"code_verifier={Verifier}&");
        builder.Append($"redirect_uri={JagexApi.Redirect}");

        request.Headers.Add("Accept", "application/json");
        request.Content = new StringContent(builder.ToString());
        request.Content.Headers.ContentType = new("application/x-www-form-urlencoded");

        using HttpResponseMessage message = await client.SendAsync(request);
        if (!message.IsSuccessStatusCode)
        {
            Console.WriteLine($"Request failure status: {message.StatusCode}");
            throw new();
        }

        string consentString = await message.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<GetAuthTokenResponse>(consentString) ?? throw new();
    }

    public async Task LoginAsync(SessionIdCache cache)
    {
        string code = await SignInStep(JagexApi.Origin, JagexApi.Redirect, JagexApi.ClientId);
        GetAuthTokenResponse tokens = await GetOAuthTokens(code);
        string idToken = await ConsentStep(tokens.id_token!);
        string sessionId = await GetSessionId(idToken);

        cache.Add(sessionId);
    }
}
