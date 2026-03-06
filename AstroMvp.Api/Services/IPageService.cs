using AstroMvp.Api.DTOs;

namespace AstroMvp.Api.Services;

public interface IPageService
{
    Task<IEnumerable<PageDto>> GetByTenantSlugAsync(string slug);
    Task<PageDto?> GetByTenantSlugAndPathAsync(string slug, string path);
    Task<PageDto?> CreateAsync(string slug, PageCreateDto dto);
    Task<PageDto?> UpdateAsync(string slug, int pageId, PageUpdateDto dto);
    Task<bool> DeleteAsync(string slug, int pageId);
}
