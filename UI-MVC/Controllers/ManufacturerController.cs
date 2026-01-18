using Microsoft.AspNetCore.Mvc;

namespace SpaceSystem.UI.MVC.Controllers;

public class ManufacturerController :Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}