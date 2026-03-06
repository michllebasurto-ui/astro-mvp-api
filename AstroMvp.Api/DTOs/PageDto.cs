namespace AstroMvp.Api.DTOs;

public class PageDto
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Path { get; set; } = "/";
    public string PageComponent { get; set; } = "Home";
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string ContentJson { get; set; } = "{}";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
