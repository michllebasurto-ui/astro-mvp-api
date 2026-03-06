using AstroMvp.Api.DTOs;

namespace AstroMvp.Api.Services;

public interface ITemplateService
{
    Task<IEnumerable<TemplateDto>> GetAllAsync();
    Task<TemplateDto?> GetByPathAsync(string path);
}
