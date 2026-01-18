using SpaceSystem.BL.Domain;

namespace SpaceSystem.UI.CA.Extensions;

public static class PlanetExtensions
{
    public static string GetInfo(this Planet planet)
    {
        return string.Format($"{planet.Name,-10} {planet.PlanetType,-12} Discovered: " +
                             $"{planet.DiscoverDate,-10:dd-MM-yyyy}");
    } 
}