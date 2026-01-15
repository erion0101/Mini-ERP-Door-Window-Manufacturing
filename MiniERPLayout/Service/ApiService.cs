using System.Text;
using System.Text.Json;
using MiniERPLayout.Models;
using MiniERPLayout.Service;

namespace MiniERPLayout.Service;

/// <summary>
/// Service për komunikim me API backend për të gjitha operacionet.
/// </summary>
public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly TokenStorageService _tokenStorage;
    private readonly IConfiguration _configuration;

    public ApiService(HttpClient httpClient, TokenStorageService tokenStorage, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _tokenStorage = tokenStorage;
        _configuration = configuration;
        
        // Set base address
        var baseUrl = configuration["ApiBaseUrl"] ?? "https://localhost:7044";
        _httpClient.BaseAddress = new Uri(baseUrl);
    }

    private void AddAuthHeader()
    {
        var token = _tokenStorage.GetAccessToken();
        if (!string.IsNullOrEmpty(token))
        {
            // Remove existing authorization header first
            _httpClient.DefaultRequestHeaders.Remove("Authorization");
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }

    /// <summary>
    /// Generic method për HTTP GET requests.
    /// </summary>
    public async Task<T?> GetAsync<T>(string endpoint)
    {
        try
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(endpoint);
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            
            return default(T);
        }
        catch
        {
            return default(T);
        }
    }

    /// <summary>
    /// Generic method për HTTP POST requests.
    /// </summary>
    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
    {
        try
        {
            AddAuthHeader();
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(endpoint, content);
            var responseJson = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                return JsonSerializer.Deserialize<TResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            
            // Për error responses, provo të deserialize si TResponse (për ApiResult<T> që kthehet edhe për errors)
            try
            {
                return JsonSerializer.Deserialize<TResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                return default(TResponse);
            }
        }
        catch
        {
            return default(TResponse);
        }
    }

    /// <summary>
    /// Generic method për HTTP PUT requests.
    /// </summary>
    public async Task<TResponse?> PutAsync<TRequest, TResponse>(string endpoint, TRequest data)
    {
        try
        {
            AddAuthHeader();
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync(endpoint, content);
            var responseJson = await response.Content.ReadAsStringAsync(); // Read content even if not success
            
            if (response.IsSuccessStatusCode)
            {
                return JsonSerializer.Deserialize<TResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            
            // For error responses, try to deserialize as TResponse (for ApiResult<T> that returns errors)
            try
            {
                return JsonSerializer.Deserialize<TResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                return default(TResponse);
            }
        }
        catch
        {
            return default(TResponse);
        }
    }
}
