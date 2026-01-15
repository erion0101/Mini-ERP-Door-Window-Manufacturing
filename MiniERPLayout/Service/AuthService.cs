using MiniERPLayout.Models;

namespace MiniERPLayout.Service;

public class AuthService
{
    private UserModel? _currentUser;

    public UserModel? CurrentUser
    {
        get => _currentUser;
        set
        {
            _currentUser = value;
            OnUserChanged?.Invoke();
        }
    }

  
    public event Action? OnUserChanged;

 
    // Mock user për demo - në production do të merret nga JWT token
    public void SetMockUser(UserRole role = UserRole.Admin)
    {
        CurrentUser = new UserModel
        {
            Id = Guid.NewGuid().ToString(),
            Email = $"{role}@minierp.com",
            FirstName = role.ToString(),
            LastName = "User",
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }
}
