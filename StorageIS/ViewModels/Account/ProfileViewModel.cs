namespace StorageIS.ViewModels.Account;

public sealed class ProfileViewModel
{
    public string Email { get; set; } = string.Empty;

    public string[] Roles { get; set; } = [];
}
