using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatis.API.Models;
using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Repositories;

namespace UrunSatis.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;

    public ProductsController(IProductRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IReadOnlyList<ProductDto>> List([FromQuery] int? categoryId, [FromQuery] bool onlyActive = true, CancellationToken ct = default)
        => await _repo.GetListAsync(categoryId, onlyActive, ct);

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken ct)
    {
        var p = await _repo.GetByIdAsync(id, ct);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<Result>> Add([FromBody] CreateProductDto model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        await _repo.AddAsync(model, ct);
        return Ok(new Result { Status = true, Message = "Ürün eklendi." });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<Result>> Update(int id, [FromBody] UpdateProductDto model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var ok = await _repo.UpdateAsync(id, model, ct);
        if (!ok) return NotFound(new Result { Status = false, Message = "Ürün bulunamadı." });
        return Ok(new Result { Status = true, Message = "Ürün güncellendi." });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<Result>> Delete(int id, CancellationToken ct)
    {
        var ok = await _repo.DeleteAsync(id, ct);
        if (!ok) return NotFound(new Result { Status = false, Message = "Ürün bulunamadı." });
        return Ok(new Result { Status = true, Message = "Ürün silindi." });
    }
}
