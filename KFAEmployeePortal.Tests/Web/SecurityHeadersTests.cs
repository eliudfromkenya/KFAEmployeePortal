using System.Net;
using Xunit;

namespace KFAEmployeePortal.Tests.Web;

public sealed class SecurityHeadersTests
{
    [Fact]
    public async Task LoginPage_HasSecurityHeaders()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var resp = await client.GetAsync("/Account/Login");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.True(resp.Headers.Contains("X-Content-Type-Options"));
        Assert.True(resp.Headers.Contains("X-Frame-Options"));
        Assert.True(resp.Headers.Contains("Referrer-Policy"));
        Assert.True(resp.Headers.Contains("Permissions-Policy"));
        Assert.True(resp.Headers.Contains("Content-Security-Policy"));
    }

    [Fact]
    public async Task UnauthenticatedRoot_RedirectsToLogin()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var resp = await client.GetAsync("/");
        Assert.True(resp.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.RedirectKeepVerb or HttpStatusCode.RedirectMethod);
        var location = resp.Headers.Location?.ToString() ?? string.Empty;
        Assert.Contains("/Account/Login", location);
    }
}

