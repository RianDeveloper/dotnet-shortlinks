using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ShortLinks.Api;

namespace ShortLinks.Tests;

public sealed class ShortLinksIntegrationTests : IClassFixture<ShortLinksWebApplicationFactory>, IDisposable
{
    private readonly ShortLinksWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ShortLinksIntegrationTests(ShortLinksWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    [Fact]
    public async Task Post_links_get_redirect_and_stats()
    {
        var created = await _client.PostAsJsonAsync("/links", new CreateLinkRequest("https://example.com/path"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var payload = await created.Content.ReadFromJsonAsync<CreateLinkResponse>();
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload.Code));
        Assert.Contains(payload.Code, payload.ShortUrl, StringComparison.Ordinal);

        var redirect = await _client.GetAsync($"/{payload.Code}");
        Assert.Equal(HttpStatusCode.Redirect, redirect.StatusCode);
        Assert.Equal("https://example.com/path", redirect.Headers.Location?.ToString());

        var statsResponse = await _client.GetAsync($"/links/{payload.Code}/stats");
        Assert.Equal(HttpStatusCode.OK, statsResponse.StatusCode);
        var stats = await statsResponse.Content.ReadFromJsonAsync<LinkStatsResponse>();
        Assert.NotNull(stats);
        Assert.Equal(payload.Code, stats.Code);
        Assert.Equal("https://example.com/path", stats.TargetUrl);
        Assert.Equal(1, stats.HitCount);
    }

    [Fact]
    public async Task Get_unknown_code_returns_not_found()
    {
        var response = await _client.GetAsync("/AbCdEfGh");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
