using SpaceSystem.BL.Domain;

namespace SpaceSystem.UI.CA.Extensions;

public static class SatelliteExtension
{
    public static string GetInfo(this Satellite satellite)
    {
        string manufacturer = string.IsNullOrWhiteSpace(satellite.Manufacturer?.Abbreviation)
            ? satellite.Manufacturer?.Name ?? "<unknown>"
            :  satellite.Manufacturer.Abbreviation;
        
        return
            string.Format($"{satellite.Name,-12} " +
                          $"Maker: {manufacturer, -15} " +
                          $"Launched: {satellite.LaunchDate,-10:dd-MM-yyyy} " +
                          $"status: {(satellite.IsOperational ? "opperational" : "inactive")}");
    } 
}