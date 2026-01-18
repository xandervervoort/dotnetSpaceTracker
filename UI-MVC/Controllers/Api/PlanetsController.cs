using Microsoft.AspNetCore.Mvc;
using SpaceSystem.BL;
using SpaceSystem.UI.MVC.Models.Dtos;

namespace SpaceSystem.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class PlanetsController : ControllerBase
{
    private readonly IManager _manager;

    public PlanetsController(IManager manager)
    {
        _manager = manager;
    }

    [HttpGet("{planetId}/satellites")]
    public ActionResult GetSatellitesOfPlanet(int planetId)
    {
        var planet =  _manager.GetPlanet(planetId);
        if (planet == null)
            return NotFound();
        
        var satelites = _manager.GetSatellitesOfPlanet(planetId)
            .Select(s => new SatelliteDto
            {
                Id = s.SatelliteId,
                Name = s.Name,
                IsOperational =  s.IsOperational,
                LaunchDate =  s.LaunchDate,
                OrbitPeriod =  s.OrbitPeriod,
            })
            .OrderBy(s => s.Id)
            .ToList();

        if (satelites.Count == 0)
            return NoContent();
        
        return Ok(satelites);
    }

    [HttpPost("{planetId}/satellites/{satelliteId}/observations")]
    public IActionResult AddObservation(int planetId, int satelliteId, NewObservationDto newObs)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var planet = _manager.GetPlanet(planetId);
        if (planet == null) return NotFound($"Planet with id {planetId} not found");

        var satellite = _manager.GetSatellite(satelliteId);
        if (satellite == null) return NotFound($"satellite with id {satelliteId} not found");

        var created = _manager.AddObservation(
            planet,
            satellite,
            newObs.ObservationDate,
            newObs.Priority,
            newObs.ObservationType
        );

        var dto = new ObservationDto
        {
            Id = created.ObservationId,
            PlanetId = planetId,
            SatelliteId = satelliteId,
            ObservationDate = created.ObservationDate,
            Priority = created.Priority,
            ObservationType = created.ObservationType
        };
        
        return Created($"/api/observations/{dto.Id}", dto);
    }
}