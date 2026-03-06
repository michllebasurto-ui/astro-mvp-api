using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AstroMvp.Api.DTOs;
using AstroMvp.Api.Services;

namespace AstroMvp.Api.Controllers;

[ApiController]
[Route("api/tenants/{slug}/pages")]
public class PagesController : ControllerBase
{
    private readonly IPageService _pageService;

    public PagesController(IPageService pageService)
    {
        _pageService = pageService;
    }

    /// <summary>List all pages for a tenant</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string slug)
    {
        var pages = await _pageService.GetByTenantSlugAsync(slug);
        return Ok(pages);
    }

    /// <summary>Get specific page by path</summary>
    [HttpGet("{**path}")]
    [ProducesResponseType(typeof(PageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByPath(string slug, string path)
    {
        // Normalize path: ensure it starts with /
        if (!path.StartsWith("/")) path = "/" + path;

        var page = await _pageService.GetByTenantSlugAndPathAsync(slug, path);
        if (page is null) return NotFound(new { message = $"Page '{path}' not found for tenant '{slug}'." });
        return Ok(page);
    }

    /// <summary>Create a new page for a tenant</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(PageDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(string slug, [FromBody] PageCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var page = await _pageService.CreateAsync(slug, dto);
        if (page is null) return NotFound(new { message = $"Tenant '{slug}' not found." });

        return CreatedAtAction(nameof(GetByPath),
            new { slug, path = page.Path.TrimStart('/') }, page);
    }

    /// <summary>Update a page</summary>
    [HttpPut("{pageId:int}")]
    [Authorize]
    [ProducesResponseType(typeof(PageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string slug, int pageId, [FromBody] PageUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var page = await _pageService.UpdateAsync(slug, pageId, dto);
        if (page is null) return NotFound(new { message = $"Page {pageId} not found for tenant '{slug}'." });
        return Ok(page);
    }

    /// <summary>Delete a page</summary>
    [HttpDelete("{pageId:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string slug, int pageId)
    {
        var deleted = await _pageService.DeleteAsync(slug, pageId);
        if (!deleted) return NotFound(new { message = $"Page {pageId} not found for tenant '{slug}'." });
        return NoContent();
    }
}
