namespace MiniERPLayout.Service;

/// <summary>
/// Service për të ruajtur access_token në memory (jo në cookie/browser).
/// refresh_token ruhet në database nga backend.
/// </summary>
public class TokenStorageService
{
    private string? _accessToken;

    public void SetAccessToken(string token)
    {
        _accessToken = token;
    }

    public string? GetAccessToken()
    {
        return _accessToken;
    }

    public void ClearAccessToken()
    {
        _accessToken = null;
    }

    public bool HasToken()
    {
        return !string.IsNullOrEmpty(_accessToken);
    }
}
