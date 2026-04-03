namespace StorageIS.ViewModels.AdminUsers;

public sealed class AdminUserEditRolesViewModel
{
    public string UserId { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public RoleCheckboxViewModel[] Roles { get; set; } = Array.Empty<RoleCheckboxViewModel>();
}

public sealed class RoleCheckboxViewModel
{
    public string Role { get; set; } = string.Empty;

    public bool Assigned { get; set; }
}
