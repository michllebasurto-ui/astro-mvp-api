using System.ComponentModel.DataAnnotations;

namespace AstroMvp.Api.Models;

public class Tenant
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Subdomain { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string TemplatePath { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string BrandName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Logo { get; set; } = string.Empty;

    [MaxLength(20)]
    public string PrimaryColor { get; set; } = "#7c3aed";

    [MaxLength(20)]
    public string? Whatsapp { get; set; }

    public string NavbarLinksJson { get; set; } = "[]";

    [MaxLength(500)]
    public string FooterText { get; set; } = string.Empty;

    public string FooterLinksJson { get; set; } = "[]";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Page> Pages { get; set; } = new List<Page>();
}
