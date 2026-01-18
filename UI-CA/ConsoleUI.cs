using System.ComponentModel.DataAnnotations;
using SpaceSystem.BL;
using SpaceSystem.BL.Domain;
using SpaceSystem.UI.CA.Extensions;

namespace SpaceSystem.UI.CA;

public class ConsoleUI
{
    private readonly IManager _manager;
    private readonly Dictionary<string, Action> _menuAction;

    public ConsoleUI(IManager manager)
    {
        _manager = manager;
        _menuAction = new Dictionary<string, Action>
        {
            { "1", ShowPlanets },
            { "2", ShowPlanetsByType },
            { "3", ShowAllSatellites },
            { "4", ShowSatellitesByOpAndLaunch },
            { "5", ShowPlanetCreate },
            { "6", ShowSatelliteCreate },
            { "7", ShowSatelliteAdd },
            { "8", ShowSatelliteRemove }
        };
    }

    public void Run()
    {
        bool showConsole = true;
        Console.WriteLine("Welcome to SpaceTracker");

        while (showConsole)
        {
            ShowMenu();
            string choice = Console.ReadLine();
            Console.Clear();

            if (choice == "0")
            {
                showConsole = false;
            } else if (_menuAction.TryGetValue(choice, out var action))
            {
                action();
            } else
            {
                Console.WriteLine("Inavllid option!");
            }
        }

        Console.WriteLine("Thank you for using SpaceTracker");
    }

    private void ShowPlanets()
    {
        IEnumerable<Planet> planets = _manager.GetAllPlanetsWithSatellitesAndManufacturers();
        foreach (Planet p in planets)
        {
            Console.WriteLine(p.GetInfo());
            foreach (Observation observation in p.Observations)
            {
                Console.Write("\t" + observation.Satellite.GetInfo() + "\n");
            }
        }
    }

    private void ShowPlanetsByType()
    {
        PlanetType type = GetEnumValue<PlanetType>();
        foreach(Planet p in _manager.GetPlanetsByType(type))
        {
            Console.WriteLine(p.GetInfo());
        }
    }

    private void ShowAllSatellites()
    {
        IEnumerable<Satellite> satellites = _manager.GetAllSatellitesWithManufacturer();
        foreach (Satellite s in satellites)
        {
            Console.WriteLine(s.GetInfo());
        }
    }

    private void ShowSatellitesByOpAndLaunch()
    {
        DateTime? date = null;
        bool? operational = null;

        Console.WriteLine("Please enter a date in next format: dd/mm/yyyy (Press enter to skip)");
        string dateString = Console.ReadLine();
        if (DateTime.TryParseExact(dateString, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None,
                out var parsedDate))
        {
            date = parsedDate;
        }

        Console.WriteLine("""
                          Please enter operational:
                          1:	opperational
                          2:	not opperational
                          (Press enter to skip)
                          """);
        switch (Console.ReadLine())
        {
            case "1":
                operational = true;
                break;
            case "2":
                operational = false;
                break;
            default:
                operational = null;
                break;
        }

        Console.Clear();
        Console.WriteLine("filtered Satellites");
        foreach (Satellite satellite in _manager.GetSatellitesByLaunchAndOperation(date, operational))
        {
            Console.WriteLine(satellite.GetInfo());
        }
    }
    
    private void ShowPlanetCreate()
    {
        Planet newPlanet;
        
        Console.WriteLine("=== Create Planet ===");
        Console.Write("Planet name: ");
        string planetName = Console.ReadLine() ?? "unknown";

        Console.Write("Planet mass (1e23 - 2e28): ");
        if (!double.TryParse(Console.ReadLine(), out double mass))
        {
            Console.WriteLine("Invalid input: mass must be a number.");
            return;
        }

        DateTime discoverDate = GetDateTime("Planet discover date (dd/MM/yyyy): ");
        PlanetType planetType = GetEnumValue<PlanetType>();
        
        
        try
        {
            newPlanet = _manager.AddPlanet(planetName, mass, discoverDate, planetType);
            Console.WriteLine($"Planet '{newPlanet.Name}' added successfully with ID {newPlanet.PlanetId}.");
        }
        catch (ValidationException e)
        {
            Console.WriteLine("Could not create Planet:");
            foreach (var msg in e.Message.Split('|'))
                Console.WriteLine($"- {msg.Trim()}");
            return;
        }
        
        if (GetBoolean("Would you like to add observations for this planet? (y/n): "))
        {
            LinkSatellitesAndPlanets(newPlanet);
        }
    }
    
    private void ShowSatelliteCreate()
    {
        Satellite newSatellite;
        
        Console.WriteLine("=== Create Satellite ===");
        Console.Write("Satellite name: ");
        string name = Console.ReadLine();

        bool isOperational = GetBoolean("Is operational (y/n), (yes/no) (true/false): ");
        DateTime launchDate = GetDateTime("Satellite launch date (dd/MM/yyyy): ");

        Console.Write("Orbit period in days (optional, press Enter to skip): ");
        string orbitInput = Console.ReadLine();
        double? orbitPeriod = null;
        if (!string.IsNullOrWhiteSpace(orbitInput))
        {
            if (double.TryParse(orbitInput.Trim().Replace(",", "."), out double parsed))
            {
                orbitPeriod = parsed;
            } else {
                Console.WriteLine("Invalid input: orbit period must be a number.");
                return;
            }
        }

        Console.WriteLine("Available manufacturers: ");
        foreach (var m in _manager.GetAllManufacturers())
            Console.WriteLine($"{m.ManufacturerId} : {m.Name} ({m.Abbreviation})");
        
        Console.Write("Enter manufacturer ID: ");
        if (!int.TryParse(Console.ReadLine(), out var manufacturerId))
        {
            Console.WriteLine("Invalid manufacturer ID entered!");
            return;
        }

        Manufacturer manufacturer = _manager.GetAllManufacturers()
            .FirstOrDefault(m => m.ManufacturerId == manufacturerId);

        if (manufacturer == null)
        {
            Console.WriteLine("No manufacturer found with that ID.");
            return;
        }
        
        try
        {
            newSatellite = _manager.AddSatellite(name, isOperational, launchDate, manufacturer, orbitPeriod);
            Console.WriteLine(
                $"Satellite '{newSatellite.Name}' added successfully with ID {newSatellite.SatelliteId}.");
        }
        catch (ValidationException e)
        {
            Console.WriteLine("Could not create Satellite:");
            foreach (var msg in e.Message.Split('|'))
                Console.WriteLine($"- {msg.Trim()}");
            return;
        }
        
        if (GetBoolean("Would you like to add observations for this satellite? (y/n):"))
        {
            LinkSatellitesAndPlanets(newSatellite);
        }
    }


    private void ShowSatelliteAdd()
    {
        Console.WriteLine("""
                             === Add Satellite to Planet ===
                             Available planets
                          """);
        foreach (var p in _manager.GetAllPlanets())
            Console.WriteLine($"{p.PlanetId} : {p.Name}");
        
        Console.WriteLine("Enter planet id:");
        if (!int.TryParse(Console.ReadLine(), out int planetId))
        {
            Console.WriteLine("Invalid planet Id");
            return;
        }

        Console.WriteLine("Available Satellites");
        foreach (var s in _manager.GetAllSatellites())
            Console.WriteLine($"{s.SatelliteId} : {s.Name}");
        
        Console.WriteLine("Enter satellite id:");
        if (!int.TryParse(Console.ReadLine(), out int satelliteId))
        {
            Console.WriteLine("Invalid satellite Id");
            return;
        }
        
        DateTime observationDate = GetDateTime("Observation start date (dd/MM/yyyy): ");
        
        Console.WriteLine("Enter priority (1-5):");
        if (!int.TryParse(Console.ReadLine(), out int priority))
        {
            Console.WriteLine("Invalid priority");
            return;
        }

        ObservationType observationType = GetEnumValue<ObservationType>();

        try
        {
            Planet p = _manager.GetPlanet(planetId);
            Satellite s = _manager.GetSatellite(satelliteId);
            Observation newObservation = _manager.AddObservation(p, s, observationDate, priority, observationType);
            Console.WriteLine(
                $"Satellite {newObservation.Satellite.Name} was added to {newObservation.Planet.Name}.");
        }
        catch (ValidationException e)
        {
            Console.WriteLine($"Could not link Satellite:");

            string[] messages = e.Message.Split('|');
            foreach (var msg in messages)
            {
                Console.WriteLine($"- {msg.Trim()}");
            }
        }
    }

    private void ShowSatelliteRemove()
    {
        Console.WriteLine("""
                          === Remove Satellite from Planet ===
                          Available planets
                          """);

        foreach (var p in _manager.GetAllPlanets())
            Console.WriteLine($"{p.PlanetId} : {p.Name}");

        if (!int.TryParse(Console.ReadLine(), out int planetId))
        {
            Console.WriteLine("Invalid id");
            return;
        }
        
        foreach (var s in _manager.GetSatellitesOfPlanet(planetId))
            Console.WriteLine($"{s.SatelliteId} : {s.Name}");
        
        if (!int.TryParse(Console.ReadLine(), out int satelliteId))
        {
            Console.WriteLine("Invalid id");
            return;
        }
        
        try
        {
            _manager.RemoveObservation(planetId, satelliteId);
            Console.WriteLine("Removed satellite from planet");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Failed to  remove Satellite from planet: {e.Message}");
        }
    }
    
    // Helper functions
    private void ShowMenu()
    {
        Console.WriteLine("""
                          What would you like to do?
                          ==========================
                          0 : Quit the menu
                          1 : Show all planets
                          2 : Show planets by planet type
                          3 : Show all satellites
                          4 : Show satellites filtered by operation and launch date
                          5 : Create a new Planet
                          6 : Create a new satellite
                          7 : Add satellite to planet
                          8 : Remove satellite from planet
                          Choice (0-8): 
                          """);
    }
    
    private T GetEnumValue<T>() where T : Enum 
    {
        Console.WriteLine("Select type from list: ");
        
        var types = Enum.GetValues(typeof(T));
        for (int i = 0; i < types.Length; i++)
            Console.WriteLine($"{i + 1}:\t{types.GetValue(i)}");

        if (!int.TryParse(Console.ReadLine(), out int value) || value < 1 || value > types.Length)
        {
            Console.WriteLine("Invalid type choice");
        }
        
        T enumValue = (T) types.GetValue(value - 1)!;
        return enumValue;
    }

    private DateTime GetDateTime(String message)
    {
        Console.Write(message);
        if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime date))
        {
            return date;
        }
        
        Console.WriteLine("Invalid date: date format must be dd/MM/yyyy. Defaulting to today");
        return DateTime.Now;
    }

    private bool GetBoolean(String message)
    {
        Console.Write(message);
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input))
            return false;

        input = input.ToLower();
        
        if (input is "y" or "yes") return true;
        if (input is "n" or "no") return false;

        if (bool.TryParse(input, out bool result)) return result;
        
        Console.WriteLine("Invalid input: using default value (False)");
        return false;
    }

    private void LinkSatellitesAndPlanets(Planet planet)
    {
        CreateObservationsForObjects<Planet, Satellite>(
            planet, 
            _manager.GetAllSatellites(),
            s => s.SatelliteId,
            s => s.Name,
            planet.Name,
            _manager.GetSatellite,
            add: (target, date, priority, type) => 
                _manager.AddObservation(planet, target, date, priority, type));
    }
    
    private void LinkSatellitesAndPlanets(Satellite satellite)
    {
        CreateObservationsForObjects<Satellite, Planet>(
            satellite, 
            _manager.GetAllPlanets(),
            p => p.PlanetId,
            p => p.Name,
            satellite.Name,
            _manager.GetPlanet,
            add: (target, date, priority, type) => 
                _manager.AddObservation(target, satellite, date, priority, type));
    }

    private void CreateObservationsForObjects<TObserver, TTarget>(
        TObserver observer,
        IEnumerable<TTarget> listTargets,
        Func<TTarget, int> getId,
        Func<TTarget, string> getName,
        string newObjectName,
        Func<int, TTarget?> tryGetTarget,
        Action<TTarget, DateTime, int, ObservationType> add ) where TTarget : class
    {
        var list = listTargets.ToList();
        Console.Clear();
        while (true)
        {
            Console.WriteLine($"""
                               ===Creating links for {newObjectName}===
                               Available {typeof(TTarget).Name}s
                               """
            );
        
            foreach (var t in list)
                Console.WriteLine($"{getId(t)}: {getName(t)}");
            
            Console.WriteLine($"Enter {typeof(TTarget).Name} ID (or done): ");
            string input = Console.ReadLine();
            if (input.Trim().ToLower() == "done") break;
            
            if (!int.TryParse(input, out int id))
            {
                Console.WriteLine("Invalid input: must be a {targetLabel} ID or 'done'.");
                continue;
            }

            var target = tryGetTarget(id);
            if (target is null)
            {
                Console.WriteLine($"No {typeof(TTarget).Name} found with ID {id}.");
                continue;
            }
            
            Console.WriteLine($"Enter priority (1-5).");
            int priority = int.TryParse(Console.ReadLine(), out int parsedPriority)
                ? parsedPriority
                : 1;
            
            ObservationType type = GetEnumValue<ObservationType>();
            DateTime date = GetDateTime("Observation start date (dd/MM/yyyy): ");

            add(target, date, priority, type);
            Console.Clear();
            Console.WriteLine($"Link created between {getName(target)} and {newObjectName}.");
        }
    }
}