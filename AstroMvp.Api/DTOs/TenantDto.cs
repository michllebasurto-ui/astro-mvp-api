namespace AstroMvp.Api.DTOs;

public class TenantDto
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty;
    public string TemplatePath { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public string PrimaryColor { get; set; } = "#7c3aed";
    public string? Whatsapp { get; set; }
    public string NavbarLinksJson { get; set; } = "[]";
    public string FooterText { get; set; } = string.Empty;
    public string FooterLinksJson { get; set; } = "[]";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<PageDto> Pages { get; set; } = new();
}
