using Microsoft.EntityFrameworkCore;
using AstroMvp.Api.Data;
using AstroMvp.Api.DTOs;
using AstroMvp.Api.Models;

namespace AstroMvp.Api.Services;

public class PageService : IPageService
{
    private readonly AppDbContext _db;

    public PageService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<PageDto>> GetByTenantSlugAsync(string slug)
    {
        var pages = await _db.Pages
            .Include(p => p.Tenant)
            .Where(p => p.Tenant.Slug == slug)
            .OrderBy(p => p.SortOrder)
            .ToListAsync();

        return pages.Select(MapToDto);
    }

    public async Task<PageDto?> GetByTenantSlugAndPathAsync(string slug, string path)
    {
        var page = await _db.Pages
            .Include(p => p.Tenant)
            .FirstOrDefaultAsync(p => p.Tenant.Slug == slug && p.Path == path);

        return page is null ? null : MapToDto(page);
    }

    public async Task<PageDto?> CreateAsync(string slug, PageCreateDto dto)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Slug == slug);
        if (tenant is null) return null;

        var page = new Page
        {
            TenantId = tenant.Id,
            Path = dto.Path,
            PageComponent = dto.PageComponent,
            MetaTitle = dto.MetaTitle,
            MetaDescription = dto.MetaDescription,
            ContentJson = dto.ContentJson,
            SortOrder = dto.SortOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Pages.Add(page);
        await _db.SaveChangesAsync();

        return MapToDto(page);
    }

    public async Task<PageDto?> UpdateAsync(string slug, int pageId, PageUpdateDto dto)
    {
        var page = await _db.Pages
            .Include(p => p.Tenant)
            .FirstOrDefaultAsync(p => p.Id == pageId && p.Tenant.Slug == slug);

        if (page is null) return null;

        if (dto.MetaTitle is not null) page.MetaTitle = dto.MetaTitle;
        if (dto.MetaDescription is not null) page.MetaDescription = dto.MetaDescription;
        if (dto.ContentJson is not null) page.ContentJson = dto.ContentJson;
        if (dto.SortOrder.HasValue) page.SortOrder = dto.SortOrder.Value;
        if (dto.IsActive.HasValue) page.IsActive = dto.IsActive.Value;
        if (dto.PageComponent is not null) page.PageComponent = dto.PageComponent;

        page.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return MapToDto(page);
    }

    public async Task<bool> DeleteAsync(string slug, int pageId)
    {
        var page = await _db.Pages
            .Include(p => p.Tenant)
            .FirstOrDefaultAsync(p => p.Id == pageId && p.Tenant.Slug == slug);

        if (page is null) return false;

        _db.Pages.Remove(page);
        await _db.SaveChangesAsync();

        return true;
    }

    private static PageDto MapToDto(Page page) => new PageDto
    {
        Id = page.Id,
        TenantId = page.TenantId,
        Path = page.Path,
        PageComponent = page.PageComponent,
        MetaTitle = page.MetaTitle,
        MetaDescription = page.MetaDescription,
        ContentJson = page.ContentJson,
        SortOrder = page.SortOrder,
        IsActive = page.IsActive,
        CreatedAt = page.CreatedAt,
        UpdatedAt = page.UpdatedAt
    };
}
