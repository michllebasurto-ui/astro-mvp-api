using AstroMvp.Api.DTOs;

namespace AstroMvp.Api.Services;

public interface ITenantService
{
    Task<(IEnumerable<TenantDto> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize, string? search, string? templatePath);
    Task<TenantDto?> GetBySlugAsync(string slug);
    Task<TenantDto?> GetBySubdomainAsync(string subdomain);
    Task<TenantDto> CreateAsync(TenantCreateDto dto);
    Task<TenantDto?> UpdateAsync(string slug, TenantUpdateDto dto);
    Task<bool> DeleteAsync(string slug);
    Task<object?> ExportAsync(string slug);
}
