using SpaceSystem.BL.Domain;

namespace SpaceSystem.DAL;

public interface IRepository
{
    // Planet functions
    void CreatePlanet(Planet planet);
    Planet ReadPlanetById(int id);
    IEnumerable<Planet> ReadAllPlanets();
    IEnumerable<Planet> ReadPlanetByType(PlanetType type);
    IEnumerable<Satellite> ReadSatellitesOfPlanet(int planetId);
    IEnumerable<Planet> ReadAllPlanetsWithSatellitesAndManufacturers();
    
    
    // Satellite functions
    void CreateSatellite(Satellite satellite);
    Satellite ReadSatelliteById(int id);
    Satellite ReadSatelliteWithPlanets(int id);
    IEnumerable<Satellite> ReadAllSatellites();
    IEnumerable<Satellite> ReadSatelliteByLaunchAndOperation(
        DateTime? launchdate = null,
        bool? isOperational = null);
    IEnumerable<Satellite> ReadAllSatellitesWithManufacturer();
    
    
    // Manufacturer functions
    void CreateManufacturer(Manufacturer manufacturer);
    Manufacturer ReadManufacturerById(int id);
    Manufacturer ReadManufacturerByName(string name);
    Manufacturer ReadManufacturerByAbbreviation(string abbreviation);
    IEnumerable<Manufacturer> ReadAllManufacturers();
    
    
    // Observation
    void CreateObservation(Observation observation);
    void DeleteObservation(int planetId, int satelliteId);
}