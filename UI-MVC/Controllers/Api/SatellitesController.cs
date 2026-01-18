using Microsoft.AspNetCore.Mvc;
using SpaceSystem.BL;

namespace SpaceSystem.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class SatellitesController : ControllerBase
{
    private readonly IManager _manager;

    public SatellitesController(IManager manager)
    {
        _manager = manager;
    }

    [HttpGet]
    public IActionResult GetAllSatellites()
    {
        var items = _manager.GetAllSatellites();
        if (!items.Any()) return NoContent();
        
        return Ok(items);
    }
}