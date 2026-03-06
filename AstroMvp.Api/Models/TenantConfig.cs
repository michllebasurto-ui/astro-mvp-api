namespace AstroMvp.Api.Models;

public class TenantConfig
{
    public string BrandName { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public string PrimaryColor { get; set; } = "#7c3aed";
    public string? Whatsapp { get; set; }
    public List<NavLink> NavbarLinks { get; set; } = new();
    public string FooterText { get; set; } = string.Empty;
    public List<NavLink> FooterLinks { get; set; } = new();
}
