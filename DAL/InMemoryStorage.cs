using SpaceSystem.BL.Domain;

namespace SpaceSystem.DAL;

internal class InMemoryStorage
{
    internal static List<Planet> Planets { get; } = new List<Planet>();
    internal static List<Satellite> Satellites { get; } = new List<Satellite>();
    internal static List<Observation> Observations { get; } = new List<Observation>();
    internal static List<Manufacturer> Manufacturers { get; } = new List<Manufacturer>();
    
}