namespace MiniERPLayout.Models;

public enum UserRole
{
    Admin,
    Manager,
    Worker
}

public static class RoleHelper
{
    public static string GetRoleColorClass(UserRole role)
    {
        return role switch
        {
            UserRole.Admin => "badge bg-purple-100 text-purple-800 border-purple-300",
            UserRole.Manager => "badge bg-blue-100 text-blue-800 border-blue-300",
            UserRole.Worker => "badge bg-gray-100 text-gray-800 border-gray-300",
            _ => "badge bg-secondary"
        };
    }
}
