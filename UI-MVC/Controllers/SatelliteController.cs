using Microsoft.AspNetCore.Mvc;
using SpaceSystem.BL;
using SpaceSystem.UI.MVC.Models;

namespace SpaceSystem.UI.MVC.Controllers;

public class SatelliteController : Controller
{
    private readonly IManager _manager;

    public SatelliteController(IManager manager)
    {
        _manager = manager;
    }
    
    public IActionResult Index()
    {
        var satellites = _manager.GetAllSatellites();
        return View(satellites);
    }

    [HttpGet]
    public IActionResult Add()
    {
        return View(new NewSatelliteViewModel());
    }

    [HttpPost]
    public IActionResult Add(NewSatelliteViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        

        var sat = _manager.AddSatellite(
            model.Name,
            model.IsOperational,
            model.LaunchDate,
            _manager.GetManufacturerById(1),
            orbitPeriod: model.OrbitPeriod);
        
        return RedirectToAction("Details", "Satellite", new { satelliteId = sat.SatelliteId });
    }

    public IActionResult Details(int satelliteId)
    {
        var sat = _manager.GetSatelliteWithPlanets(satelliteId);
        return View(sat);
    }
}