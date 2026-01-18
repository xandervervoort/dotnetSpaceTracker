using SpaceSystem.BL.Domain;

namespace SpaceSystem.DAL;

public class InMemoryRepository : IRepository
{
    // Planet 
    public void CreatePlanet(Planet planet)
    {
        InMemoryStorage.Planets.Add(planet);
        planet.PlanetId = InMemoryStorage.Planets.Any() ?
            InMemoryStorage.Planets.Max(p => p.PlanetId) + 1 : 1;
    }
    
    public Planet ReadPlanetById(int id)
    {
        return InMemoryStorage.Planets.Find(planet => planet.PlanetId == id);
    }

    public IEnumerable<Planet> ReadAllPlanets()
    {
        return InMemoryStorage.Planets;
    }

    public IEnumerable<Planet> ReadPlanetByType(PlanetType type)
    {
        return InMemoryStorage.Planets
            .Where(planet => planet.PlanetType == type);
    }

    public IEnumerable<Satellite> ReadSatellitesOfPlanet(int planetId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Planet> ReadAllPlanetsWithSatellitesAndManufacturers()
    {
        throw new NotImplementedException();
    }

    // Satellite
    public void CreateSatellite(Satellite satellite)
    {
        InMemoryStorage.Satellites.Add(satellite);
        satellite.SatelliteId = InMemoryStorage.Satellites.Any() ?
            InMemoryStorage.Satellites.Max(s => s.SatelliteId) + 1 : 1;
    }
    
    public Satellite ReadSatelliteById(int id)
    {
        return InMemoryStorage.Satellites.Find(s => s.SatelliteId == id);
    }

    public Satellite ReadSatelliteWithPlanets(int id)
    {
        throw new NotImplementedException();
    }
    
    public IEnumerable<Satellite> ReadAllSatellites()
    {
        return InMemoryStorage.Satellites;
    }

    public IEnumerable<Satellite> ReadSatelliteByLaunchAndOperation(
        DateTime? launchdate = null,
        bool? isOperational = null)
    {
        List<Satellite> result = InMemoryStorage.Satellites;

        if (launchdate.HasValue)
        {
            result = result.Where(satellite => satellite.LaunchDate > launchdate).ToList();
        }

        if (isOperational.HasValue)
        {
            result = result.Where(satellite => satellite.IsOperational == isOperational).ToList();
        }

        return result;
    }

    public IEnumerable<Satellite> ReadAllSatellitesWithManufacturer()
    {
        throw new NotImplementedException();
    }

    // Manufacturers
    public void CreateManufacturer(Manufacturer manufacturer)
    {
        InMemoryStorage.Manufacturers.Add(manufacturer);
        manufacturer.ManufacturerId = InMemoryStorage.Manufacturers.Any()
            ? InMemoryStorage.Manufacturers.Max(m => m.ManufacturerId) + 1 : 1;
    }
    public Manufacturer ReadManufacturerById(int id)
    {
        return InMemoryStorage.Manufacturers.Find(m => m.ManufacturerId == id);
    }
    
    public Manufacturer ReadManufacturerByName(string name)
    {
        return InMemoryStorage.Manufacturers.Find(manufacturer => manufacturer.Name == name);
    }
    
    public Manufacturer ReadManufacturerByAbbreviation(string abbreviation)
    {
        return InMemoryStorage.Manufacturers.Find(manufacturer => manufacturer.Abbreviation == abbreviation);
    }
    
    public IEnumerable<Manufacturer> ReadAllManufacturers()
    {
        return InMemoryStorage.Manufacturers;
    }
    
    // Observations
    public void CreateObservation(Observation observation)
    {
        throw new NotImplementedException();
    }

    public void DeleteObservation(int planetId, int satelliteId)
    {
        throw new NotImplementedException();
    }
    
    
    // Seed
    public static void Seed()
    {
        var manufacturers = new[]
        {
            new Manufacturer("National Aeronautics and Space Administration", "American government",
                new DateTime(1958, 7, 29), "NASA"),
            new Manufacturer("European Space Agency", "Josef Aschbacher",
                new DateTime(1975, 5, 30), "ESA"),
            new Manufacturer("Japan Aerospace Exploration Agency", "Japan",
                new DateTime(2003, 10, 1), "JAXA"),
            new Manufacturer("Roscomos", owner: "Russian goverment", foundingDate:
                new DateTime(1992, 2, 25))
        };

        var planets = new[]
        {
            new Planet("Mercury", 3.301e23, new DateTime(1631, 11, 7), PlanetType.Terrestrial),
            new Planet("Venus", 4.867e24, new DateTime(1610, 12, 14), PlanetType.Terrestrial),
            new Planet("Earth", 5.972e24, new DateTime(1, 1, 1), PlanetType.Terrestrial),
            new Planet("Mars", 6.417e23, new DateTime(1610, 12, 29), PlanetType.Terrestrial),
            new Planet("Jupiter", 1.898e27, new DateTime(1610, 1, 7), PlanetType.GasGiant),
            new Planet("Saturn", 5.683e26, new DateTime(1610, 7, 25), PlanetType.GasGiant),
            new Planet("Uranus", 8.681e25, new DateTime(1781, 3, 13), PlanetType.IceGiant),
            new Planet("Neptune", 1.024e26, new DateTime(1846, 9, 23), PlanetType.IceGiant),
            new Planet("Pluto", 1.309e22, new DateTime(1930, 2, 18), PlanetType.Dwarf)
        };

        var satellites = new[]
        {
            new Satellite("Hubble", true, new DateTime(1990, 4, 24), manufacturers[0], 0.067),
            new Satellite("Voyager 1", false, new DateTime(1997, 9, 5), manufacturers[0]),
            new Satellite("Cassini", false, new DateTime(1997, 10, 15), manufacturers[1], 16.0),
            new Satellite("Akatsuki", false, new DateTime(2010, 5, 20), manufacturers[2], 10.5),
            new Satellite("Juno", true, new DateTime(2011, 8, 5), manufacturers[0], 53.0),
            new Satellite("New Horizons", false, new DateTime(2006, 1, 19), manufacturers[0]),
            new Satellite("BepiColombo", true, new DateTime(2018, 10, 20), manufacturers[1])
        };

        manufacturers[0].ProducedSatellites.Add(satellites[0]);
        manufacturers[0].ProducedSatellites.Add(satellites[1]);
        manufacturers[0].ProducedSatellites.Add(satellites[4]);
        manufacturers[0].ProducedSatellites.Add(satellites[5]);
        manufacturers[0].ProducedSatellites.Add(satellites[2]);
        manufacturers[0].ProducedSatellites.Add(satellites[6]);
        manufacturers[0].ProducedSatellites.Add(satellites[3]);

        InMemoryStorage.Manufacturers.AddRange(manufacturers);
        InMemoryStorage.Planets.AddRange(planets);
        InMemoryStorage.Satellites.AddRange(satellites);

        var observations = new List<Observation>();
        
        void AddObservation(Planet p, Satellite s, DateTime observationDate, int priority, ObservationType type)
        {
            var observation = new Observation{Planet = p, Satellite = s, ObservationDate = observationDate, 
                Priority =  priority, ObservationType = type};
            p.Observations.Add(observation);
            s.Observations.Add(observation);
            observations.Add(observation);
        }

        AddObservation(planets[0], satellites[6], new DateTime(2019, 11, 1), 1,
            ObservationType.IMAGING); // Mercury ↔ BepiColombo
        AddObservation(planets[1], satellites[0], new DateTime(1991, 5, 10), 2,
            ObservationType.SPECTROSCOPY); // Venus ↔ Hubble
        AddObservation(planets[2], satellites[0], new DateTime(1995, 6, 1), 1,
            ObservationType.IMAGING); // Earth ↔ Hubble
        AddObservation(planets[2], satellites[1], new DateTime(1979, 3, 5), 1,
            ObservationType.TELEMETRY); // Earth ↔ Voyager 1
        AddObservation(planets[2], satellites[6], new DateTime(2020, 2, 10), 3,
            ObservationType.RADAR); // Earth ↔ BepiColombo
        AddObservation(planets[3], satellites[4], new DateTime(2016, 7, 4), 1,
            ObservationType.IMAGING); // Mars ↔ Juno
        AddObservation(planets[4], satellites[1], new DateTime(1979, 7, 9), 1,
            ObservationType.IMAGING); // Jupiter ↔ Voyager 1
        AddObservation(planets[4], satellites[4], new DateTime(2017, 9, 1), 2,
            ObservationType.SPECTROSCOPY); // Jupiter ↔ Juno
        AddObservation(planets[5], satellites[2], new DateTime(2004, 7, 1), 1,
            ObservationType.IMAGING); // Saturn ↔ Cassini
        AddObservation(planets[8], satellites[5], new DateTime(2015, 7, 14), 1,
            ObservationType.IMAGING); // Pluto ↔ New Horizons

        InMemoryStorage.Observations.AddRange(observations);
    }
    
}