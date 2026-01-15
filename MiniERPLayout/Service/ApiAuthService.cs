using System.Text;
using System.Text.Json;
using MiniERPLayout.Models;

namespace MiniERPLayout.Service;

/// <summary>
/// Service për komunikim me API backend për authentication.
/// </summary>
public class ApiAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly TokenStorageService _tokenStorage;

    public ApiAuthService(HttpClient httpClient, IConfiguration configuration, TokenStorageService tokenStorage)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _tokenStorage = tokenStorage;
    }

    private string ApiBaseUrl => _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7044";

    /// <summary>
    /// Login me email dhe password.
    /// Access token ruhet në memory, refresh token në HttpOnly cookie.
    /// </summary>
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        try
        {
            var loginUrl = $"{ApiBaseUrl}/api/Auth/Login";

            var json = JsonSerializer.Serialize(new
            {
                email = request.Email,
                password = request.Password
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(loginUrl, content);

            var responseJson = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var authResult = JsonSerializer.Deserialize<AuthResultDtoResponse>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (authResult?.Success == true && !string.IsNullOrEmpty(authResult.AccessToken))
                {
                    // Ruaj access_token në memory (refresh token është në HttpOnly cookie)
                    _tokenStorage.SetAccessToken(authResult.AccessToken);

                    // Krijo UserModel - do të përditësohet nga token claims
                    var user = new UserModel
                    {
                        Email = request.Email
                    };

                    return new AuthResponse
                    {
                        IsSuccess = true,
                        AccessToken = authResult.AccessToken,
                        RefreshToken = null, // Not accessible from JavaScript (HttpOnly cookie)
                        User = user
                    };
                }

                return new AuthResponse
                {
                    IsSuccess = false,
                    Error = authResult?.Message ?? "Login failed"
                };
            }
            else
            {
                // Nëse është BadRequest, provo të deserialize si string (mesazh error)
                string errorMsg = responseJson;
                try
                {
                    var errorObj = JsonSerializer.Deserialize<JsonElement>(responseJson);
                    if (errorObj.TryGetProperty("message", out var messageProp))
                        errorMsg = messageProp.GetString() ?? responseJson;
                    else if (errorObj.TryGetProperty("error", out var errorProp))
                        errorMsg = errorProp.GetString() ?? responseJson;
                }
                catch { }

                return new AuthResponse
                {
                    IsSuccess = false,
                    Error = errorMsg
                };
            }
        }
        catch (Exception ex)
        {
            return new AuthResponse
            {
                IsSuccess = false,
                Error = $"Error: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Refresh access token duke përdorur refresh_token nga HttpOnly cookie.
    /// Refresh token dërgohet automatikisht nga browser në cookie.
    /// </summary>
    public async Task<bool> TryRefreshTokenAsync()
    {
        try
        {
            // Refresh token is sent automatically via HttpOnly cookie
            var refreshUrl = $"{ApiBaseUrl}/api/Auth/RefreshToken";
            var response = await _httpClient.PostAsync(refreshUrl, null);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<AuthResultDtoResponse>(responseJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result?.Success == true && !string.IsNullOrEmpty(result.AccessToken))
                {
                    _tokenStorage.SetAccessToken(result.AccessToken);
                    return true;
                }
            }
        }
        catch
        {
            // Silent failure - token refresh failed
        }

        return false;
    }

    /// <summary>
    /// Logout - clear refresh token cookie dhe access token në memory.
    /// </summary>
    public async Task LogoutAsync()
    {
        try
        {
            // Call backend to clear refresh token cookie
            await _httpClient.PostAsync($"{ApiBaseUrl}/api/Auth/Logout", null);
        }
        catch
        {
            // Silent failure
        }
        finally
        {
            // Clear access token from memory
            _tokenStorage.ClearAccessToken();
        }
    }
}

// DTO për API response (matches AuthResult record nga backend)
public class AuthResultDtoResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
}
