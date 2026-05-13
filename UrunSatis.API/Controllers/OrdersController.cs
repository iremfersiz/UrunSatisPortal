using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatis.API.Models;
using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Models.Entities;
using UrunSatis.API.Repositories;

namespace UrunSatis.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _repo;

    public OrdersController(IOrderRepository repo)
    {
        _repo = repo;
    }

    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var uid = UserId;
        if (string.IsNullOrEmpty(uid))
            return Unauthorized();

        var order = await _repo.CreateAsync(uid, dto, ct);
        if (order is null)
            return BadRequest(new Result { Status = false, Message = "Sipariş oluşturulamadı (stok veya ürün)." });
        return Ok(order);
    }

    [HttpGet("my")]
    public async Task<IReadOnlyList<OrderDto>> MyOrders(CancellationToken ct)
    {
        var uid = UserId!;
        return await _repo.GetByUserAsync(uid, ct);
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IReadOnlyList<OrderDto>> All(CancellationToken ct)
        => await _repo.GetAllAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken ct)
    {
        var o = await _repo.GetByIdAsync(id, ct);
        if (o is null) return NotFound();

        var uid = UserId;
        if (string.IsNullOrEmpty(uid))
            return Unauthorized();

        if (!User.IsInRole(AppRoles.Admin) && o.UserId != uid)
            return Forbid();

        return Ok(o);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<Result>> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var ok = await _repo.UpdateStatusAsync(id, dto.Status, ct);
        if (!ok) return NotFound(new Result { Status = false, Message = "Sipariş bulunamadı." });
        return Ok(new Result { Status = true, Message = "Durum güncellendi." });
    }
}
