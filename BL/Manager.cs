using System.ComponentModel.DataAnnotations;
using SpaceSystem.BL.Domain;
using SpaceSystem.DAL;

namespace SpaceSystem.BL;

    public class Manager(IRepository repository) : IManager
{
    // Planet
    public Planet AddPlanet(string name, double mass, DateTime discoverDate, PlanetType type,
        ICollection<Observation> observations = null)
    {
        Planet planetToCreate = new Planet(name, mass, discoverDate, type, observations);
        
        List<ValidationResult> errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(planetToCreate,
            new ValidationContext(planetToCreate),
            errors, validateAllProperties: true);

        if (!isValid)
            throw new ValidationException(string.Join("|", errors)); 

        repository.CreatePlanet(planetToCreate);
        return planetToCreate;
    }
    
    public Planet GetPlanet(int id)
    {
        return repository.ReadPlanetById(id);
    }

    public IEnumerable<Planet> GetAllPlanets()
    {
        return repository.ReadAllPlanets();
    }

    public IEnumerable<Planet> GetPlanetsByType(PlanetType type)
    {
        return repository.ReadPlanetByType(type);
    }
    
    public IEnumerable<Satellite> GetSatellitesOfPlanet(int planetId)
    {
        return repository.ReadSatellitesOfPlanet(planetId);
    }

    public IEnumerable<Planet> GetAllPlanetsWithSatellitesAndManufacturers()
    {
        return  repository.ReadAllPlanetsWithSatellitesAndManufacturers();
    }

    // Satellite 
    public Satellite AddSatellite(string name, bool isOperational, DateTime launchDate, Manufacturer manufacturer
        ,double? orbitPeriod = null, ICollection<Observation> observations = null)
    {
        Satellite satelliteToCreate =
            new Satellite(name, isOperational, launchDate, manufacturer, orbitPeriod, observations);
        
        List<ValidationResult> errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(satelliteToCreate,
            new ValidationContext(satelliteToCreate),
            errors, validateAllProperties: true);

        if (!isValid)
            throw new ValidationException(string.Join("|", errors));

        repository.CreateSatellite(satelliteToCreate);
        return satelliteToCreate;
    }
    
    public Satellite GetSatellite(int id)
    {
        return repository.ReadSatelliteById(id);
    }

    public Satellite GetSatelliteWithPlanets(int id)
    {
        return  repository.ReadSatelliteWithPlanets(id);
    }

    public IEnumerable<Satellite> GetAllSatellites()
    {
        return repository.ReadAllSatellites();
    }

    public IEnumerable<Satellite> GetSatellitesByLaunchAndOperation(DateTime? launchdate = null, bool? operational = null)
    {
        return repository.ReadSatelliteByLaunchAndOperation(launchdate, operational);
    }

    public IEnumerable<Satellite> GetAllSatellitesWithManufacturer()
    {
        return repository.ReadAllSatellitesWithManufacturer();
    }
    
    // Manufacturer
    public Manufacturer AddManufacturer(string name, string owner, DateTime foundingDate, string abbreviation = ""
        , ICollection<Satellite> producedSatellites = null)
    {
        Manufacturer manufacturerToCreate = 
            new Manufacturer(name, owner, foundingDate, abbreviation,  producedSatellites);

        List<ValidationResult> errors = new List<ValidationResult>();
        bool isvalid = Validator.TryValidateObject(manufacturerToCreate,
            new ValidationContext(manufacturerToCreate),
            errors, validateAllProperties: true);
        
        if (!isvalid)
            throw new ValidationException(string.Join("|", errors)); 
        
        repository.CreateManufacturer(manufacturerToCreate);
        return manufacturerToCreate;
    }

    public Manufacturer GetManufacturerById(int id)
    {
        return repository.ReadManufacturerById(id);
    }

    public Manufacturer GetManufacturerByName(string name)
    {
        return repository.ReadManufacturerByName(name);
    }
    
    public Manufacturer GetManufacturerByAbbreviation(string abbreviation)
    {
        return repository.ReadManufacturerByAbbreviation(abbreviation);
    }
    
    public IEnumerable<Manufacturer> GetAllManufacturers()
    {
        return repository.ReadAllManufacturers();
    }
    
    // Observation
    public Observation AddObservation(Planet planet, Satellite satellite, DateTime observationDate
        ,int priority, ObservationType observationType)
    {
        Observation observationToCreate =
            new Observation {Planet =  planet, Satellite = satellite, ObservationDate = observationDate
                , Priority = priority,  ObservationType = observationType};
        
        List<ValidationResult> errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(observationToCreate,
            new ValidationContext(observationToCreate),
            errors, validateAllProperties: true);

        if (!isValid)
            throw new ValidationException(string.Join("|", errors)); 

        repository.CreateObservation(observationToCreate);
        return observationToCreate;
    }

    public void RemoveObservation(int planetId, int satelliteId)
    {
        repository.DeleteObservation(planetId, satelliteId);
    }
}