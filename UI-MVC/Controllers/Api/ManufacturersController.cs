using Microsoft.AspNetCore.Mvc;
using SpaceSystem.BL;
using SpaceSystem.UI.MVC.Models.Dtos;

namespace SpaceSystem.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class ManufacturersController : ControllerBase
{
    private readonly IManager _manager;

    public ManufacturersController(IManager manager)
    {
        _manager = manager;
    }

    [HttpGet]
    public ActionResult<IEnumerable<ManufacturerDto>> GetManufacturers()
    {
        var manufacturers = _manager.GetAllManufacturers().ToList();
        
        if (!manufacturers.Any())
            return NoContent();

        var results = manufacturers.Select(m => new ManufacturerDto
        {
            Id = m.ManufacturerId,
            Name = m.Name,
            Abbreviation =  m.Abbreviation,
            Owner =  m.Owner,
            FoundingDate =  m.FoundingDate
        }).OrderBy(m=>m.Id).ToList();
        
        return Ok(results);
    }

    
    [HttpGet("{manufacturerId}")]
    public IActionResult GetManufacturer(int manufacturerId)
    {
        var manufacturer = _manager.GetManufacturerById(manufacturerId);
        if (manufacturer == null)
            return NotFound();
        
        return Ok(new ManufacturerDto
        {
            Id =  manufacturer.ManufacturerId,
            Name = manufacturer.Name,
            Abbreviation = manufacturer.Abbreviation,
            Owner = manufacturer.Owner,
            FoundingDate = manufacturer.FoundingDate
        });
    }
    
    [HttpPost]
    public IActionResult AddManufacturer(newManufacturerDto newMan)
    {
        var createdManufacturer = _manager.AddManufacturer(
            newMan.Name, 
            newMan.Owner, 
            newMan.FoundingDate, 
            newMan.Abbreviation);

        var dto = new ManufacturerDto
        {
            Id = createdManufacturer.ManufacturerId,
            Name = createdManufacturer.Name,
            Abbreviation = createdManufacturer.Abbreviation,
            Owner = createdManufacturer.Owner,
            FoundingDate = createdManufacturer.FoundingDate
        };
        
        return CreatedAtAction("GetManufacturer", 
            new { manufacturerId = createdManufacturer.ManufacturerId }
            , dto);
    }
}