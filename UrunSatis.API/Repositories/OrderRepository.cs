using Microsoft.EntityFrameworkCore;
using UrunSatis.API.Data;
using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Models.Entities;

namespace UrunSatis.API.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _db;

    public OrderRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<OrderDto?> CreateAsync(string userId, CreateOrderDto dto, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        var lines = dto.Lines.GroupBy(l => l.ProductId).Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) }).ToList();
        var productIds = lines.Select(l => l.ProductId).ToList();

        var products = await _db.Products.Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        decimal total = 0;
        foreach (var line in lines)
        {
            if (!products.TryGetValue(line.ProductId, out var p) || !p.IsActive)
                return null;
            if (p.Stock < line.Quantity)
                return null;
            total += p.Price * line.Quantity;
        }

        var order = new Order
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = total,
            Status = OrderStatus.Beklemede
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        foreach (var line in lines)
        {
            var p = products[line.ProductId];
            _db.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = p.Id,
                Quantity = line.Quantity,
                UnitPrice = p.Price
            });
            p.Stock -= line.Quantity;
        }

        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return await GetByIdAsync(order.Id, ct);
    }

    public async Task<IReadOnlyList<OrderDto>> GetByUserAsync(string userId, CancellationToken ct = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                CreatedAt = o.CreatedAt,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                UserEmail = o.User != null ? o.User.Email : null,
                Lines = o.Items.Select(i => new OrderLineDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product != null ? i.Product.Name : string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.UnitPrice * i.Quantity
                }).ToList()
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                CreatedAt = o.CreatedAt,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                UserEmail = o.User != null ? o.User.Email : null,
                Lines = o.Items.Select(i => new OrderLineDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product != null ? i.Product.Name : string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.UnitPrice * i.Quantity
                }).ToList()
            })
            .ToListAsync(ct);
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.Id == id)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                CreatedAt = o.CreatedAt,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                UserEmail = o.User != null ? o.User.Email : null,
                Lines = o.Items.Select(i => new OrderLineDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product != null ? i.Product.Name : string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.UnitPrice * i.Quantity
                }).ToList()
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<bool> UpdateStatusAsync(int id, OrderStatus status, CancellationToken ct = default)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id, ct);
        if (order is null) return false;
        order.Status = status;
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
