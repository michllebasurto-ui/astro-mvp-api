using System.ComponentModel.DataAnnotations;

namespace AstroMvp.Api.DTOs;

public class PageUpdateDto
{
    [MaxLength(200)]
    public string? MetaTitle { get; set; }

    [MaxLength(500)]
    public string? MetaDescription { get; set; }

    public string? ContentJson { get; set; }

    public int? SortOrder { get; set; }

    public bool? IsActive { get; set; }

    [MaxLength(100)]
    public string? PageComponent { get; set; }
}
