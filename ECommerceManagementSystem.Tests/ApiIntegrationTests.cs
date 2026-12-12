using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
namespace ECommerceManagementSystem.Tests;

public class ApiIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UnknownEndpoint_ReturnsNotFound()
    {
        var response = await _client.GetAsync(
            "/api/integration-test-not-found");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CartEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/cart");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OrderEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/orders");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProductEndpoint_WithoutToken_RemainsPublic()
    {
        var response = await _client.GetAsync("/api/product");

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    [Fact]
    public async Task RegisterAndLogin_ReturnsCustomerToken()
    {
        var email = $"customer_{Guid.NewGuid():N}@test.local";
        const string password = "Customer@Test123";

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                name = "Integration Customer",
                email,
                password
            });

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email,
                password
            });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        using var document = JsonDocument.Parse(
            await loginResponse.Content.ReadAsStringAsync());

        var root = document.RootElement;

        Assert.True(root.TryGetProperty("token", out var token));
        Assert.False(string.IsNullOrWhiteSpace(token.GetString()));

        Assert.Equal("Customer", root.GetProperty("role").GetString());
    }

    [Fact]
    public async Task CustomerToken_CannotCreateProduct_ReturnsForbidden()
    {
        var email = $"customer_{Guid.NewGuid():N}@test.local";
        const string password = "Customer@Test123";

        await _client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                name = "Regular Customer",
                email,
                password
            });

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email,
                password
            });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        using var document = JsonDocument.Parse(
            await loginResponse.Content.ReadAsStringAsync());

        var token = document.RootElement.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        using var request = new HttpRequestMessage(
            HttpMethod.Post, "/api/product");

        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", token);

        request.Content = JsonContent.Create(new
        {
            productName = "Unauthorized Product",
            sku = "UNAUTH-001",
            price = 100,
            stockQuantity = 10,
            categoryId = 1
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithMissingRequiredFields_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                email = "invalid@test.local",
                password = "Customer@Test123"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CartEndpoint_WithInvalidToken_ReturnsUnauthorized()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/cart");

        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                "invalid.jwt.token");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AdminLogin_ReturnsAdminToken()
    {
        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = "admin@test.local",
                password = "TestAdmin@12345"
            });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        using var document = JsonDocument.Parse(
            await loginResponse.Content.ReadAsStringAsync());

        var root = document.RootElement;

        Assert.True(root.TryGetProperty("token", out var token));
        Assert.False(string.IsNullOrWhiteSpace(token.GetString()));

        Assert.Equal("Admin", root.GetProperty("role").GetString());
    }

}