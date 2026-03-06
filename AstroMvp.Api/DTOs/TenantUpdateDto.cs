using System.ComponentModel.DataAnnotations;

namespace AstroMvp.Api.DTOs;

public class TenantUpdateDto
{
    [MaxLength(200)]
    public string? BrandName { get; set; }

    [MaxLength(500)]
    public string? Logo { get; set; }

    [MaxLength(20)]
    public string? PrimaryColor { get; set; }

    [MaxLength(20)]
    public string? Whatsapp { get; set; }

    public string? NavbarLinksJson { get; set; }

    [MaxLength(500)]
    public string? FooterText { get; set; }

    public string? FooterLinksJson { get; set; }

    [MaxLength(200)]
    public string? TemplatePath { get; set; }

    public bool? IsActive { get; set; }
}
