using Microsoft.AspNetCore.Mvc;
using AstroMvp.Api.DTOs;
using AstroMvp.Api.Services;

namespace AstroMvp.Api.Controllers;

[ApiController]
[Route("api/templates")]
public class TemplatesController : ControllerBase
{
    private readonly ITemplateService _templateService;

    public TemplatesController(ITemplateService templateService)
    {
        _templateService = templateService;
    }

    /// <summary>List all available templates</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TemplateDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var templates = await _templateService.GetAllAsync();
        return Ok(templates);
    }

    /// <summary>Get template details with available pages by path</summary>
    [HttpGet("{**path}")]
    [ProducesResponseType(typeof(TemplateDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByPath(string path)
    {
        var template = await _templateService.GetByPathAsync(path);
        if (template is null) return NotFound(new { message = $"Template '{path}' not found." });
        return Ok(template);
    }
}
