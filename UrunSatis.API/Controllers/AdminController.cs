using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatis.API.Models;
using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Models.Entities;

namespace UrunSatis.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = AppRoles.Admin)]
public class AdminController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserListItemDto>>> Users(CancellationToken ct)
    {
        var list = await _userManager.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync(ct);
        var result = new List<UserListItemDto>();
        foreach (var u in list)
        {
            var roles = await _userManager.GetRolesAsync(u);
            result.Add(new UserListItemDto
            {
                Id = u.Id,
                Email = u.Email,
                UserName = u.UserName,
                FullName = u.FullName,
                Roles = roles
            });
        }
        return Ok(result);
    }

    [HttpPost("roles/assign")]
    public async Task<ActionResult<Result>> AssignRole([FromBody] AssignRoleDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        if (!await _roleManager.RoleExistsAsync(dto.RoleName))
            return BadRequest(new Result { Status = false, Message = "Rol tanımlı değil." });

        var user = await _userManager.FindByIdAsync(dto.UserId);
        if (user is null)
            return NotFound(new Result { Status = false, Message = "Kullanıcı yok." });

        var add = await _userManager.AddToRoleAsync(user, dto.RoleName);
        if (!add.Succeeded)
            return BadRequest(new Result { Status = false, Message = string.Join("; ", add.Errors.Select(e => e.Description)) });

        return Ok(new Result { Status = true, Message = "Rol atandı." });
    }

    [HttpPost("roles/remove")]
    public async Task<ActionResult<Result>> RemoveRole([FromBody] AssignRoleDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var user = await _userManager.FindByIdAsync(dto.UserId);
        if (user is null)
            return NotFound(new Result { Status = false, Message = "Kullanıcı yok." });

        var remove = await _userManager.RemoveFromRoleAsync(user, dto.RoleName);
        if (!remove.Succeeded)
            return BadRequest(new Result { Status = false, Message = string.Join("; ", remove.Errors.Select(e => e.Description)) });

        return Ok(new Result { Status = true, Message = "Rol kaldırıldı." });
    }
}
