using OrderService.DTOs;

namespace OrderService.Services;

public class ProductServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProductServiceClient> _logger;

    public ProductServiceClient(HttpClient httpClient, ILogger<ProductServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProductResponseDto?> GetProductAsync(int productId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/products/{productId}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<ProductResponseDto>();

            _logger.LogWarning("Product {ProductId} not found in Product Service", productId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Product Service for product {ProductId}", productId);
            return null;
        }
    }
}