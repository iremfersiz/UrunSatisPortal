using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Models.Entities;

namespace UrunSatis.API.Repositories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Category> AddAsync(CreateCategoryDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
