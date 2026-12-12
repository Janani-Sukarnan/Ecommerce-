
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ECommerceManagementSystem.Tests;

public class ApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    // --------------------------------------------------
    // Existing integration tests
    // --------------------------------------------------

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

        Assert.NotEqual(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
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
            new { email, password });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        using var document = JsonDocument.Parse(
            await loginResponse.Content.ReadAsStringAsync());

        var root = document.RootElement;

        Assert.True(root.TryGetProperty("token", out var token));
        Assert.False(string.IsNullOrWhiteSpace(token.GetString()));

        Assert.Equal(
            "Customer",
            root.GetProperty("role").GetString());
    }

    [Fact]
    public async Task CustomerToken_CannotCreateProduct_ReturnsForbidden()
    {
        var token = await RegisterCustomerAndGetTokenAsync();

        using var response = await SendAuthorizedAsync(
            HttpMethod.Post,
            "/api/product",
            token,
            new
            {
                productName = "Unauthorized Product",
                sku = $"UNAUTH-{Guid.NewGuid():N}",
                price = 100,
                stockQuantity = 10,
                categoryId = 1
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithMissingRequiredFields_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                email = $"invalid_{Guid.NewGuid():N}@test.local",
                password = "Customer@Test123"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CartEndpoint_WithInvalidToken_ReturnsUnauthorized()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/cart");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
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

        Assert.Equal(
            "Admin",
            root.GetProperty("role").GetString());
    }

    // --------------------------------------------------
    // Task 10.1 - Product management
    // --------------------------------------------------

    [Fact]
    public async Task Admin_CanCreateReadUpdateSearchAndDeleteProduct()
    {
        var adminToken = await GetAdminTokenAsync();
        var categoryId = await CreateCategoryAsync(adminToken);

        var productId = await CreateProductAsync(
            adminToken,
            categoryId,
            stock: 20);

        // Read product
        using var getResponse = await SendAuthorizedAsync(
            HttpMethod.Get,
            $"/api/product/{productId}",
            adminToken);

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var productDocument = JsonDocument.Parse(
            await getResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            "Integration Product",
            productDocument.RootElement
                .GetProperty("productName")
                .GetString());

        // Update product
        using var updateResponse = await SendAuthorizedAsync(
            HttpMethod.Put,
            $"/api/product/{productId}",
            adminToken,
            new
            {
                productName = "Updated Integration Product",
                description = "Updated through integration test",
                sku = $"UPDATED-{Guid.NewGuid():N}",
                price = 35.50m,
                stockQuantity = 17,
                categoryId,
                isActive = true
            });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        // Search products
        var searchResponse = await _client.GetAsync(
            "/api/product/search?searchTerm=Updated%20Integration");

        Assert.Equal(HttpStatusCode.OK, searchResponse.StatusCode);

        using var searchDocument = JsonDocument.Parse(
            await searchResponse.Content.ReadAsStringAsync());

        Assert.True(
            searchDocument.RootElement
                .GetProperty("totalCount")
                .GetInt32() >= 1);


        // Soft-delete product
        using var deleteResponse = await SendAuthorizedAsync(
            HttpMethod.Delete,
            $"/api/product/{productId}",
            adminToken);

        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode);

        // Verify the product is preserved but inactive.
        using var inactiveResponse = await _client.GetAsync(
            $"/api/product/{productId}");

        Assert.Equal(HttpStatusCode.OK, inactiveResponse.StatusCode);

        using var inactiveDocument = JsonDocument.Parse(
            await inactiveResponse.Content.ReadAsStringAsync());

        Assert.False(
            inactiveDocument.RootElement
                .GetProperty("isActive")
                .GetBoolean());

    }

    // --------------------------------------------------
    // Task 10.2 - Cart management
    // --------------------------------------------------

    [Fact]
    public async Task Customer_CanAddUpdateReadAndRemoveCartItem()
    {
        var customerToken = await RegisterCustomerAndGetTokenAsync();
        var adminToken = await GetAdminTokenAsync();

        var categoryId = await CreateCategoryAsync(adminToken);

        var productId = await CreateProductAsync(
            adminToken,
            categoryId,
            stock: 15);

        // Add item
        using var addResponse = await SendAuthorizedAsync(
            HttpMethod.Post,
            "/api/cart/items",
            customerToken,
            new
            {
                productId,
                quantity = 2
            });

        Assert.Equal(HttpStatusCode.OK, addResponse.StatusCode);

        using var addDocument = JsonDocument.Parse(
            await addResponse.Content.ReadAsStringAsync());

        var cartItemId = addDocument.RootElement
            .GetProperty("items")[0]
            .GetProperty("cartItemId")
            .GetInt32();

        Assert.Equal(
            2,
            addDocument.RootElement
                .GetProperty("totalItems")
                .GetInt32());

        // Read cart
        using var getResponse = await SendAuthorizedAsync(
            HttpMethod.Get,
            "/api/cart",
            customerToken);

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        // Update quantity
        using var updateResponse = await SendAuthorizedAsync(
            HttpMethod.Put,
            $"/api/cart/items/{cartItemId}",
            customerToken,
            new { quantity = 3 });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        using var updateDocument = JsonDocument.Parse(
            await updateResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            3,
            updateDocument.RootElement
                .GetProperty("totalItems")
                .GetInt32());

        // Remove item
        using var deleteResponse = await SendAuthorizedAsync(
            HttpMethod.Delete,
            $"/api/cart/items/{cartItemId}",
            customerToken);

        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

        using var deleteDocument = JsonDocument.Parse(
            await deleteResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            0,
            deleteDocument.RootElement
                .GetProperty("totalItems")
                .GetInt32());
    }

    // --------------------------------------------------
    // Task 10.3 - Checkout and orders
    // --------------------------------------------------

    [Fact]
    public async Task Customer_CanCheckoutViewOrderAndCancelIt()
    {
        var customerToken = await RegisterCustomerAndGetTokenAsync();
        var adminToken = await GetAdminTokenAsync();

        var categoryId = await CreateCategoryAsync(adminToken);

        var productId = await CreateProductAsync(
            adminToken,
            categoryId,
            stock: 10);

        // Add product to cart
        using var addResponse = await SendAuthorizedAsync(
            HttpMethod.Post,
            "/api/cart/items",
            customerToken,
            new
            {
                productId,
                quantity = 2
            });

        Assert.Equal(HttpStatusCode.OK, addResponse.StatusCode);

        // Checkout
        using var checkoutResponse = await SendAuthorizedAsync(
            HttpMethod.Post,
            "/api/orders/checkout",
            customerToken,
            new
            {
                addressLine1 = "123 Integration Street",
                addressLine2 = "Test Area",
                city = "Coimbatore",
                state = "Tamil Nadu",
                postalCode = "641001",
                country = "India",
                paymentMethod = "TestPayment"
            });

        Assert.Equal(HttpStatusCode.OK, checkoutResponse.StatusCode);

        using var checkoutDocument = JsonDocument.Parse(
            await checkoutResponse.Content.ReadAsStringAsync());

        var orderId = checkoutDocument.RootElement
            .GetProperty("orderId")
            .GetInt32();

        Assert.True(orderId > 0);

        Assert.Equal(
            50m,
            checkoutDocument.RootElement
                .GetProperty("totalAmount")
                .GetDecimal());

        Assert.Equal(
            "Confirmed",
            checkoutDocument.RootElement
                .GetProperty("orderStatus")
                .GetString());

        // Order history
        using var historyResponse = await SendAuthorizedAsync(
            HttpMethod.Get,
            "/api/orders",
            customerToken);

        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);

        using var historyDocument = JsonDocument.Parse(
            await historyResponse.Content.ReadAsStringAsync());

        Assert.Contains(
            historyDocument.RootElement.EnumerateArray(),
            order => order.GetProperty("orderId").GetInt32() == orderId);

        // Order details
        using var detailsResponse = await SendAuthorizedAsync(
            HttpMethod.Get,
            $"/api/orders/{orderId}",
            customerToken);

        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);

        // Cancel order
        using var cancelResponse = await SendAuthorizedAsync(
            HttpMethod.Post,
            $"/api/orders/{orderId}/cancel",
            customerToken);

        Assert.Equal(HttpStatusCode.OK, cancelResponse.StatusCode);

        // Verify cancellation
        using var cancelledDetailsResponse = await SendAuthorizedAsync(
            HttpMethod.Get,
            $"/api/orders/{orderId}",
            customerToken);

        using var cancelledDocument = JsonDocument.Parse(
            await cancelledDetailsResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            "Cancelled",
            cancelledDocument.RootElement
                .GetProperty("orderStatus")
                .GetString());
    }

    // --------------------------------------------------
    // Task 10.4 - Inventory management
    // --------------------------------------------------

    [Fact]
    public async Task Admin_CanViewAdjustAndCheckLowStockInventory()
    {
        var adminToken = await GetAdminTokenAsync();
        var categoryId = await CreateCategoryAsync(adminToken);

        var productId = await CreateProductAsync(
            adminToken,
            categoryId,
            stock: 4);

        // Read inventory
        using var inventoryResponse = await SendAuthorizedAsync(
            HttpMethod.Get,
            "/api/admin/inventory",
            adminToken);

        Assert.Equal(HttpStatusCode.OK, inventoryResponse.StatusCode);

        using var inventoryDocument = JsonDocument.Parse(
            await inventoryResponse.Content.ReadAsStringAsync());

        Assert.Contains(
            inventoryDocument.RootElement.EnumerateArray(),
            item => item.GetProperty("productId").GetInt32() == productId);

        // Adjust stock
        using var adjustResponse = await SendAuthorizedAsync(
            HttpMethod.Post,
            $"/api/admin/inventory/{productId}/adjust",
            adminToken,
            new
            {
                quantityChange = 3,
                reason = "Integration test stock adjustment"
            });

        Assert.Equal(HttpStatusCode.OK, adjustResponse.StatusCode);

        using var adjustDocument = JsonDocument.Parse(
            await adjustResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            7,
            adjustDocument.RootElement
                .GetProperty("availableStock")
                .GetInt32());

        // Check low-stock endpoint
        using var lowStockResponse = await SendAuthorizedAsync(
            HttpMethod.Get,
            "/api/admin/inventory/low-stock",
            adminToken);

        Assert.Equal(HttpStatusCode.OK, lowStockResponse.StatusCode);

        using var lowStockDocument = JsonDocument.Parse(
            await lowStockResponse.Content.ReadAsStringAsync());

        Assert.Contains(
            lowStockDocument.RootElement.EnumerateArray(),
            item => item.GetProperty("productId").GetInt32() == productId);
    }

    // --------------------------------------------------
    // Task 10.5 - Inventory authorization
    // --------------------------------------------------

    [Fact]
    public async Task Customer_CannotAccessAdminInventory()
    {
        var customerToken = await RegisterCustomerAndGetTokenAsync();

        using var response = await SendAuthorizedAsync(
            HttpMethod.Get,
            "/api/admin/inventory",
            customerToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // --------------------------------------------------
    // Task 11 - Negative API integration tests
    // --------------------------------------------------

    [Fact]
    public async Task AdminInventory_WithoutToken_ReturnsUnauthorized()
    {
        using var response = await _client.GetAsync(
            "/api/admin/inventory");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        using var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = "unknown_user@test.local",
                password = "WrongPassword@123"
            });

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_ReturnsBadRequest()
    {
        using var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                name = "Invalid Email Customer",
                email = "not-an-email",
                password = "Customer@Test123"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task GetProduct_WithNonExistingId_ReturnsNotFound()
    {
        using var response = await _client.GetAsync(
            "/api/product/2147483647");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task Customer_CannotGetNonExistingOrder_ReturnsNotFound()
    {
        var customerToken =
            await RegisterCustomerAndGetTokenAsync();

        using var response = await SendAuthorizedAsync(
            HttpMethod.Get,
            "/api/orders/2147483647",
            customerToken);

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }


    // --------------------------------------------------
    // Shared test helpers
    // --------------------------------------------------

    private async Task<string> RegisterCustomerAndGetTokenAsync()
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
            new { email, password });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        using var document = JsonDocument.Parse(
            await loginResponse.Content.ReadAsStringAsync());

        return document.RootElement
            .GetProperty("token")
            .GetString()!;
    }

    private async Task<string> GetAdminTokenAsync()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = "admin@test.local",
                password = "TestAdmin@12345"
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        return document.RootElement
            .GetProperty("token")
            .GetString()!;
    }

    private async Task<int> CreateCategoryAsync(string adminToken)
    {
        using var response = await SendAuthorizedAsync(
            HttpMethod.Post,
            "/api/category",
            adminToken,
            new
            {
                categoryName = $"Integration Category {Guid.NewGuid():N}",
                description = "Category created for API integration testing"
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        return document.RootElement
            .GetProperty("categoryId")
            .GetInt32();
    }

    private async Task<int> CreateProductAsync(
        string adminToken,
        int categoryId,
        int stock)
    {
        using var response = await SendAuthorizedAsync(
            HttpMethod.Post,
            "/api/product",
            adminToken,
            new
            {
                productName = "Integration Product",
                description = "Product created for API integration testing",
                sku = $"TEST-{Guid.NewGuid():N}",
                price = 25.00m,
                stockQuantity = stock,
                categoryId
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        return document.RootElement
            .GetProperty("productId")
            .GetInt32();
    }

    private async Task<HttpResponseMessage> SendAuthorizedAsync(
        HttpMethod method,
        string url,
        string token,
        object? body = null)
    {
        var request = new HttpRequestMessage(method, url);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await _client.SendAsync(request);
    }
}
