using Microsoft.EntityFrameworkCore;
using AstroMvp.Api.Data;
using AstroMvp.Api.DTOs;
using AstroMvp.Api.Models;

namespace AstroMvp.Api.Services;

public class TemplateService : ITemplateService
{
    private readonly AppDbContext _db;

    public TemplateService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TemplateDto>> GetAllAsync()
    {
        var templates = await _db.Templates
            .Where(t => t.IsActive)
            .OrderBy(t => t.Category)
            .ThenBy(t => t.Name)
            .ToListAsync();

        return templates.Select(MapToDto);
    }

    public async Task<TemplateDto?> GetByPathAsync(string path)
    {
        var template = await _db.Templates
            .FirstOrDefaultAsync(t => t.Path == path && t.IsActive);

        return template is null ? null : MapToDto(template);
    }

    private static TemplateDto MapToDto(Template template) => new TemplateDto
    {
        Id = template.Id,
        Path = template.Path,
        Name = template.Name,
        Category = template.Category,
        Description = template.Description,
        AvailablePagesJson = template.AvailablePagesJson,
        PreviewImageUrl = template.PreviewImageUrl,
        IsActive = template.IsActive
    };
}
