using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AcademicManager.Contracts;

namespace AcademicManager.Services;

public sealed class TokenStore
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public SemaphoreSlim RefreshLock { get; } = new(1, 1);
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);
    public void Clear() { AccessToken = null; RefreshToken = null; Email = null; Role = null; }
}

public sealed class ApiAuthorizationHandler(TokenStore tokenStore, IHttpClientFactory clientFactory) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var currentToken = tokenStore.AccessToken;
        if (!string.IsNullOrWhiteSpace(currentToken)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", currentToken);
        var response = await base.SendAsync(request, cancellationToken);
        if (response.StatusCode != HttpStatusCode.Unauthorized || string.IsNullOrWhiteSpace(tokenStore.RefreshToken)) return response;
        response.Dispose();
        await tokenStore.RefreshLock.WaitAsync(cancellationToken);
        try
        {
            if (tokenStore.AccessToken == currentToken)
            {
                var refreshClient = clientFactory.CreateClient("Refresh");
                var refreshUri = new Uri(new Uri(request.RequestUri!.GetLeftPart(UriPartial.Authority) + "/"), "api/auth/refresh");
                var refreshResponse = await refreshClient.PostAsJsonAsync(refreshUri, new RefreshRequest(tokenStore.RefreshToken), cancellationToken);
                if (!refreshResponse.IsSuccessStatusCode)
                {
                    tokenStore.Clear();
                    return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                }
                var refreshed = await refreshResponse.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: cancellationToken);
                if (refreshed is null)
                {
                    tokenStore.Clear();
                    return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                }
                tokenStore.AccessToken = refreshed.AccessToken;
                tokenStore.RefreshToken = refreshed.RefreshToken;
                tokenStore.Email = refreshed.Email;
                tokenStore.Role = refreshed.Role;
            }
        }
        finally { tokenStore.RefreshLock.Release(); }
        var retry = await CloneAsync(request, cancellationToken);
        retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        return await base.SendAsync(retry, cancellationToken);
    }

    private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri) { Version = request.Version, VersionPolicy = request.VersionPolicy };
        foreach (var header in request.Headers) clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        if (request.Content is not null)
        {
            var bytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
            clone.Content = new ByteArrayContent(bytes);
            foreach (var header in request.Content.Headers) clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        return clone;
    }
}
