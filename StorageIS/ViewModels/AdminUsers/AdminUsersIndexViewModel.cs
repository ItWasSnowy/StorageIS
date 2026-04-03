namespace StorageIS.ViewModels.AdminUsers;

public sealed class AdminUsersIndexViewModel
{
    public UserRowViewModel[] Users { get; set; } = Array.Empty<UserRowViewModel>();
}

public sealed class UserRowViewModel
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Roles { get; set; } = string.Empty;
}
