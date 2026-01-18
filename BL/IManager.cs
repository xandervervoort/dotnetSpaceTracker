using SpaceSystem.BL.Domain;

namespace SpaceSystem.BL;

public interface IManager
{
    // Planet
    Planet AddPlanet(string name, double mass, DateTime discoverDate, PlanetType type,
        ICollection<Observation> observations = null);
    Planet GetPlanet(int id);
    IEnumerable<Planet> GetAllPlanets();
    IEnumerable<Planet> GetPlanetsByType(PlanetType type);
    IEnumerable<Satellite> GetSatellitesOfPlanet(int planetId);
    IEnumerable<Planet> GetAllPlanetsWithSatellitesAndManufacturers();

    
    // Satellite
    Satellite AddSatellite(string name, bool isOperational, DateTime launchDate, Manufacturer manufacturer,
        double? orbitPeriod = null, ICollection<Observation> observations = null);
    Satellite GetSatellite(int id);
    Satellite GetSatelliteWithPlanets(int id);
    IEnumerable<Satellite> GetAllSatellites();
    IEnumerable<Satellite> GetSatellitesByLaunchAndOperation(DateTime? launchdate = null, 
        bool? operaional = null);
    IEnumerable<Satellite>GetAllSatellitesWithManufacturer();
    
    
    // Manufacturers
    Manufacturer AddManufacturer(string name, string owner, DateTime foundingDate, string abbreviation = ""
        , ICollection<Satellite> producedSatellites = null);
    Manufacturer GetManufacturerById(int id);
    Manufacturer GetManufacturerByName(string name);
    Manufacturer GetManufacturerByAbbreviation(string abbreviation);
    IEnumerable<Manufacturer> GetAllManufacturers();
    
    
    // Observation
    Observation AddObservation(Planet planet, Satellite satellite, DateTime observationDate
        ,int priority, ObservationType observationType);
    void RemoveObservation(int planetId, int satelliteId);
}