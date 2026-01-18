using Microsoft.AspNetCore.Mvc;
using SpaceSystem.BL;
using SpaceSystem.UI.MVC.Models;
using SpaceSystem.UI.MVC.Models.Dtos;

namespace SpaceSystem.UI.MVC.Controllers;

public class PlanetController : Controller
{
    private readonly IManager _manager;

    public PlanetController(IManager manager)
    {
        _manager = manager;
    }
    
    [HttpGet]
    public IActionResult Details(int planetId)
    {
        var plan = _manager.GetPlanet(planetId);
        if (plan == null) return NotFound();

        var viewModel = new NewObservationViewModel
        {
            Planet = plan
        };
            
        return View(viewModel);
    }
}