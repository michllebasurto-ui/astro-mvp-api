using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using AstroMvp.Api.Data;
using AstroMvp.Api.DTOs;
using AstroMvp.Api.Models;

namespace AstroMvp.Api.Services;

public class TenantService : ITenantService
{
    private readonly AppDbContext _db;

    public TenantService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IEnumerable<TenantDto> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize, string? search, string? templatePath)
    {
        var query = _db.Tenants.Include(t => t.Pages).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(t =>
                t.Slug.ToLower().Contains(search) ||
                t.BrandName.ToLower().Contains(search) ||
                t.Subdomain.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(templatePath))
        {
            query = query.Where(t => t.TemplatePath == templatePath);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items.Select(MapToDto), totalCount);
    }

    public async Task<TenantDto?> GetBySlugAsync(string slug)
    {
        var tenant = await _db.Tenants
            .Include(t => t.Pages.Where(p => p.IsActive).OrderBy(p => p.SortOrder))
            .FirstOrDefaultAsync(t => t.Slug == slug);

        return tenant is null ? null : MapToDto(tenant);
    }

    public async Task<TenantDto?> GetBySubdomainAsync(string subdomain)
    {
        var tenant = await _db.Tenants
            .Include(t => t.Pages.Where(p => p.IsActive).OrderBy(p => p.SortOrder))
            .FirstOrDefaultAsync(t => t.Subdomain == subdomain);

        return tenant is null ? null : MapToDto(tenant);
    }

    public async Task<TenantDto> CreateAsync(TenantCreateDto dto)
    {
        var tenant = new Tenant
        {
            Slug = dto.Slug,
            Subdomain = dto.Subdomain,
            TemplatePath = dto.TemplatePath,
            BrandName = dto.BrandName,
            Logo = dto.Logo,
            PrimaryColor = dto.PrimaryColor,
            Whatsapp = dto.Whatsapp,
            NavbarLinksJson = dto.NavbarLinksJson,
            FooterText = dto.FooterText,
            FooterLinksJson = dto.FooterLinksJson,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Tenants.Add(tenant);
        await _db.SaveChangesAsync();

        return MapToDto(tenant);
    }

    public async Task<TenantDto?> UpdateAsync(string slug, TenantUpdateDto dto)
    {
        var tenant = await _db.Tenants
            .Include(t => t.Pages)
            .FirstOrDefaultAsync(t => t.Slug == slug);

        if (tenant is null) return null;

        if (dto.BrandName is not null) tenant.BrandName = dto.BrandName;
        if (dto.Logo is not null) tenant.Logo = dto.Logo;
        if (dto.PrimaryColor is not null) tenant.PrimaryColor = dto.PrimaryColor;
        if (dto.Whatsapp is not null) tenant.Whatsapp = dto.Whatsapp;
        if (dto.NavbarLinksJson is not null) tenant.NavbarLinksJson = dto.NavbarLinksJson;
        if (dto.FooterText is not null) tenant.FooterText = dto.FooterText;
        if (dto.FooterLinksJson is not null) tenant.FooterLinksJson = dto.FooterLinksJson;
        if (dto.TemplatePath is not null) tenant.TemplatePath = dto.TemplatePath;
        if (dto.IsActive.HasValue) tenant.IsActive = dto.IsActive.Value;

        tenant.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return MapToDto(tenant);
    }

    public async Task<bool> DeleteAsync(string slug)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Slug == slug);
        if (tenant is null) return false;

        tenant.IsActive = false;
        tenant.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<object?> ExportAsync(string slug)
    {
        var tenant = await _db.Tenants
            .Include(t => t.Pages.Where(p => p.IsActive).OrderBy(p => p.SortOrder))
            .FirstOrDefaultAsync(t => t.Slug == slug && t.IsActive);

        if (tenant is null) return null;

        var navbarLinks = ParseJson<List<NavLink>>(tenant.NavbarLinksJson) ?? new List<NavLink>();
        var footerLinks = ParseJson<List<NavLink>>(tenant.FooterLinksJson) ?? new List<NavLink>();

        var pages = tenant.Pages.Select(p => new
        {
            path = p.Path,
            component = p.PageComponent,
            meta = new
            {
                title = p.MetaTitle,
                description = p.MetaDescription
            },
            content = ParseJson<object>(p.ContentJson) ?? new { }
        }).ToList();

        return new
        {
            slug = tenant.Slug,
            subdomain = tenant.Subdomain,
            templatePath = tenant.TemplatePath,
            config = new
            {
                brandName = tenant.BrandName,
                logo = tenant.Logo,
                primaryColor = tenant.PrimaryColor,
                whatsapp = tenant.Whatsapp,
                navbarLinks = navbarLinks.Select(l => new { label = l.Label, href = l.Href }),
                footerText = tenant.FooterText,
                footerLinks = footerLinks.Select(l => new { label = l.Label, href = l.Href })
            },
            pages
        };
    }

    private static T? ParseJson<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch
        {
            return default;
        }
    }

    private static TenantDto MapToDto(Tenant tenant) => new TenantDto
    {
        Id = tenant.Id,
        Slug = tenant.Slug,
        Subdomain = tenant.Subdomain,
        TemplatePath = tenant.TemplatePath,
        BrandName = tenant.BrandName,
        Logo = tenant.Logo,
        PrimaryColor = tenant.PrimaryColor,
        Whatsapp = tenant.Whatsapp,
        NavbarLinksJson = tenant.NavbarLinksJson,
        FooterText = tenant.FooterText,
        FooterLinksJson = tenant.FooterLinksJson,
        IsActive = tenant.IsActive,
        CreatedAt = tenant.CreatedAt,
        UpdatedAt = tenant.UpdatedAt,
        Pages = tenant.Pages.Select(MapPageToDto).ToList()
    };

    private static PageDto MapPageToDto(Page page) => new PageDto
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
