using System.ComponentModel.DataAnnotations;

namespace AstroMvp.Api.DTOs;

public class PageCreateDto
{
    [Required]
    [MaxLength(200)]
    public string Path { get; set; } = "/";

    [Required]
    [MaxLength(100)]
    public string PageComponent { get; set; } = "Home";

    [MaxLength(200)]
    public string MetaTitle { get; set; } = string.Empty;

    [MaxLength(500)]
    public string MetaDescription { get; set; } = string.Empty;

    public string ContentJson { get; set; } = "{}";

    public int SortOrder { get; set; } = 0;
}
