using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatis.API.Models;
using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Repositories;

namespace UrunSatis.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _repo;

    public CategoriesController(ICategoryRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IReadOnlyList<CategoryDto>> GetList(CancellationToken ct)
        => await _repo.GetAllAsync(ct);

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
    {
        var c = await _repo.GetByIdAsync(id, ct);
        return c is null ? NotFound() : Ok(c);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<Result>> Add([FromBody] CreateCategoryDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        await _repo.AddAsync(dto, ct);
        return Ok(new Result { Status = true, Message = "Kategori eklendi." });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<Result>> Update(int id, [FromBody] UpdateCategoryDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var ok = await _repo.UpdateAsync(id, dto, ct);
        if (!ok) return NotFound(new Result { Status = false, Message = "Kategori bulunamadı." });
        return Ok(new Result { Status = true, Message = "Kategori güncellendi." });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<Result>> Delete(int id, CancellationToken ct)
    {
        var ok = await _repo.DeleteAsync(id, ct);
        if (!ok)
            return BadRequest(new Result { Status = false, Message = "Silinemedi (kategori yok veya ürün bağlı)." });
        return Ok(new Result { Status = true, Message = "Kategori silindi." });
    }
}
