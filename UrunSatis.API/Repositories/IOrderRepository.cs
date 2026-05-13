using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Models.Entities;

namespace UrunSatis.API.Repositories;

public interface IOrderRepository
{
    Task<OrderDto?> CreateAsync(string userId, CreateOrderDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> GetByUserAsync(string userId, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken ct = default);
    Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> UpdateStatusAsync(int id, OrderStatus status, CancellationToken ct = default);
}
