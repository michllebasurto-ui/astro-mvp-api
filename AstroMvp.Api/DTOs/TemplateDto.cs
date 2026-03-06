namespace AstroMvp.Api.DTOs;

public class TemplateDto
{
    public int Id { get; set; }
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AvailablePagesJson { get; set; } = "[]";
    public string PreviewImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
