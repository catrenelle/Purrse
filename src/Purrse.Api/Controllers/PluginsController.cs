using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purrse.Api.Services;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PluginsController : ControllerBase
{
    private readonly PluginService _pluginService;

    public PluginsController(PluginService pluginService) => _pluginService = pluginService;

    [HttpGet]
    public ActionResult GetAll()
    {
        var plugins = _pluginService.GetPlugins().Select(p => new
        {
            p.Id, p.Name, p.Version, p.Description
        });
        return Ok(plugins);
    }
}
