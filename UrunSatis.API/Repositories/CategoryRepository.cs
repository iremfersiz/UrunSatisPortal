using Microsoft.EntityFrameworkCore;
using UrunSatis.API.Data;
using UrunSatis.API.Models.DTOs;
using UrunSatis.API.Models.Entities;

namespace UrunSatis.API.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _db;

    public CategoryRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description })
            .ToListAsync(ct);
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Category> AddAsync(CreateCategoryDto dto, CancellationToken ct = default)
    {
        var entity = new Category { Name = dto.Name, Description = dto.Description };
        _db.Categories.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken ct = default)
    {
        var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null) return false;
        entity.Name = dto.Name;
        entity.Description = dto.Description;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null) return false;
        if (entity.Products.Count > 0) return false;
        _db.Categories.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
