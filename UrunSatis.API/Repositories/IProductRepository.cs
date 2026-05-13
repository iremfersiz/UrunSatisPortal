using UrunSatis.API.Models.DTOs;

namespace UrunSatis.API.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<ProductDto>> GetListAsync(int? categoryId, bool onlyActive, CancellationToken ct = default);
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductDto> AddAsync(CreateProductDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateProductDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
