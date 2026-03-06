using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AstroMvp.Api.DTOs;
using AstroMvp.Api.Services;

namespace AstroMvp.Api.Controllers;

[ApiController]
[Route("api/tenants")]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    /// <summary>List all tenants with pagination, search, and template filter</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? templatePath = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var (items, totalCount) = await _tenantService.GetAllAsync(page, pageSize, search, templatePath);

        return Ok(new
        {
            items,
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        });
    }

    /// <summary>Get tenant by subdomain</summary>
    [HttpGet("by-subdomain/{subdomain}")]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySubdomain(string subdomain)
    {
        var tenant = await _tenantService.GetBySubdomainAsync(subdomain);
        if (tenant is null) return NotFound(new { message = $"Tenant with subdomain '{subdomain}' not found." });
        return Ok(tenant);
    }

    /// <summary>Get tenant by slug (includes pages)</summary>
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var tenant = await _tenantService.GetBySlugAsync(slug);
        if (tenant is null) return NotFound(new { message = $"Tenant '{slug}' not found." });
        return Ok(tenant);
    }

    /// <summary>Export tenant data as JSON (same format as astro-mvp-multitenant JSON files)</summary>
    [HttpGet("{slug}/export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Export(string slug)
    {
        var data = await _tenantService.ExportAsync(slug);
        if (data is null) return NotFound(new { message = $"Tenant '{slug}' not found." });
        return Ok(data);
    }

    /// <summary>Create a new tenant</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] TenantCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var tenant = await _tenantService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetBySlug), new { slug = tenant.Slug }, tenant);
    }

    /// <summary>Update tenant by slug</summary>
    [HttpPut("{slug}")]
    [Authorize]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string slug, [FromBody] TenantUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var tenant = await _tenantService.UpdateAsync(slug, dto);
        if (tenant is null) return NotFound(new { message = $"Tenant '{slug}' not found." });
        return Ok(tenant);
    }

    /// <summary>Soft delete tenant by slug</summary>
    [HttpDelete("{slug}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string slug)
    {
        var deleted = await _tenantService.DeleteAsync(slug);
        if (!deleted) return NotFound(new { message = $"Tenant '{slug}' not found." });
        return NoContent();
    }
}
