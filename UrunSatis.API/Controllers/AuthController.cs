using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UrunSatis.API.Models;
using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Models.Entities;
using UrunSatis.API.Services;

namespace UrunSatis.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwt;

    public AuthController(UserManager<ApplicationUser> userManager, IJwtTokenService jwt)
    {
        _userManager = userManager;
        _jwt = jwt;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<Result>> Register([FromBody] RegisterDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            EmailConfirmed = true,
            FullName = dto.FullName
        };

        var create = await _userManager.CreateAsync(user, dto.Password);
        if (!create.Succeeded)
        {
            return BadRequest(new Result
            {
                Status = false,
                Message = string.Join("; ", create.Errors.Select(e => e.Description))
            });
        }

        await _userManager.AddToRoleAsync(user, AppRoles.User);

        return Ok(new Result { Status = true, Message = "Kayıt tamamlandı. Giriş yapabilirsiniz." });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(new Result { Status = false, Message = "E-posta veya şifre hatalı." });

        var roles = await _userManager.GetRolesAsync(user);
        var (token, exp) = _jwt.CreateToken(user, roles);

        return Ok(new TokenResponseDto
        {
            Token = token,
            ExpiresAt = exp,
            Email = user.Email ?? string.Empty,
            Roles = roles
        });
    }
}
