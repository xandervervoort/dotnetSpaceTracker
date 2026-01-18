using Microsoft.EntityFrameworkCore;
using SpaceSystem.BL.Domain;

namespace SpaceSystem.DAL.EF;

public class EFRepository : IRepository
{
    private readonly PlanetDbContext _planetDbContext;

    public EFRepository(PlanetDbContext planetDbContext)
    {
        _planetDbContext = planetDbContext;
    }
    
    // Planets
    public void CreatePlanet(Planet planet)
    {
        _planetDbContext.Planets.Add(planet);
        _planetDbContext.SaveChanges();
    }
    
    public Planet ReadPlanetById(int id)
    {
        return _planetDbContext.Planets.Find(id);
    }

    public IEnumerable<Planet> ReadAllPlanets()
    {
        return _planetDbContext.Planets.ToList();
    }

    public IEnumerable<Planet> ReadPlanetByType(PlanetType type)
    {
        return _planetDbContext.Planets.Where(p => p.PlanetType == type).ToList();
    }

    public IEnumerable<Satellite> ReadSatellitesOfPlanet(int planetId)
    {
        return _planetDbContext.Satellites
            .Where(s => s.Observations.Any(o => o.Planet.PlanetId == planetId))
            .ToList();
    }

    public IEnumerable<Planet> ReadAllPlanetsWithSatellitesAndManufacturers()
    {
        return _planetDbContext.Planets
            .Include(p => p.Observations)
            .ThenInclude(o => o.Satellite)
            .ThenInclude(s => s.Manufacturer)
            .ToList();
    }
    
    // Satellites
    public void CreateSatellite(Satellite satellite)
    {
        _planetDbContext.Satellites.Add(satellite);
        _planetDbContext.SaveChanges();
    }
    
    public Satellite ReadSatelliteById(int id)
    {
        return _planetDbContext.Satellites.Find(id);
    }

    public Satellite ReadSatelliteWithPlanets(int id)
    {
        return _planetDbContext.Satellites
            .Include(s => s.Observations)
            .ThenInclude(o => o.Planet)
            .SingleOrDefault(s => s.SatelliteId == id);
    }
    
    public IEnumerable<Satellite> ReadAllSatellites()
    {
        return _planetDbContext.Satellites.ToList();
    }

    public IEnumerable<Satellite> ReadSatelliteByLaunchAndOperation(DateTime? launchdate = null,
        bool? isOperational = null)
    {
        IQueryable<Satellite> query = _planetDbContext.Satellites;

        if (launchdate.HasValue)
        {
            query = query.Where(satellite => satellite.LaunchDate > launchdate.Value);
        }

        if (isOperational.HasValue)
        {
            query = query.Where(s => s.IsOperational == isOperational.Value);
        }

        return query.ToList();
    }

    public IEnumerable<Satellite> ReadAllSatellitesWithManufacturer()
    {
        return _planetDbContext.Satellites
            .Include(s => s.Manufacturer)
            .ToList();
    }
    
    // Manufacturers
    public void CreateManufacturer(Manufacturer manufacturer)
    {
        _planetDbContext.Manufacturers.Add(manufacturer);
        _planetDbContext.SaveChanges();
    }
    
    public Manufacturer ReadManufacturerById(int id)
    {
        return _planetDbContext.Manufacturers.Find(id);
    }
    
    public Manufacturer ReadManufacturerByName(string name)
    {
        return _planetDbContext.Manufacturers.Find(name);
    }

    public Manufacturer ReadManufacturerByAbbreviation(string abbreviation)
    {
        return _planetDbContext.Manufacturers.Find(abbreviation);
    }

    public IEnumerable<Manufacturer> ReadAllManufacturers()
    {
        return _planetDbContext.Manufacturers.ToList();
    }
    
    // Observation
    public void CreateObservation(Observation observation)
    {
        _planetDbContext.Observations.Add(observation);
        _planetDbContext.SaveChanges();
    }

    public void DeleteObservation(int planetId, int satelliteId)
    {
        var observations = _planetDbContext.Observations
            .Where(o => o.Planet.PlanetId == planetId && o.Satellite.SatelliteId == satelliteId)
            .ToList();

        if (observations.Any())
        {
            _planetDbContext.Observations.RemoveRange(observations);
            _planetDbContext.SaveChanges();
        }
    }
}