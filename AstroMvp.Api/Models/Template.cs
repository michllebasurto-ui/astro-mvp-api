using System.ComponentModel.DataAnnotations;

namespace AstroMvp.Api.Models;

public class Template
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Path { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public string AvailablePagesJson { get; set; } = "[]";

    [MaxLength(500)]
    public string PreviewImageUrl { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
