using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StorageIS.Infrastructure.Identity;
using StorageIS.ViewModels.AdminUsers;

namespace StorageIS.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public sealed class AdminUsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminUsersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderBy(x => x.Email)
            .ToListAsync();

        var rows = new List<UserRowViewModel>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            rows.Add(new UserRowViewModel
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? string.Empty,
                Roles = roles.Count == 0 ? "" : string.Join(", ", roles.OrderBy(x => x))
            });
        }

        return View(new AdminUsersIndexViewModel { Users = rows.ToArray() });
    }

    [HttpGet]
    public async Task<IActionResult> EditRoles(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var assigned = await _userManager.GetRolesAsync(user);
        var roles = AppRoles.All
            .Select(r => new RoleCheckboxViewModel { Role = r, Assigned = assigned.Contains(r) })
            .ToArray();

        return View(new AdminUserEditRolesViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? user.UserName ?? string.Empty,
            Roles = roles
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRoles(AdminUserEditRolesViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user is null)
        {
            return NotFound();
        }

        var assigned = await _userManager.GetRolesAsync(user);

        foreach (var role in AppRoles.All)
        {
            var shouldHave = model.Roles?.FirstOrDefault(x => x.Role == role)?.Assigned == true;
            var has = assigned.Contains(role);

            if (shouldHave && !has)
            {
                await _userManager.AddToRoleAsync(user, role);
            }
            else if (!shouldHave && has)
            {
                await _userManager.RemoveFromRoleAsync(user, role);
            }
        }

        return RedirectToAction(nameof(Index));
    }
}
