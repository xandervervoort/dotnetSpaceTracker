using SpaceSystem.BL.Domain;

namespace SpaceSystem.UI.CA.Extensions;

public static class ManufacturerExtensions
{
    public static string GetInfo(this Manufacturer manufacturer)
    {
        return string.Format($"{manufacturer.Name} owned by {manufacturer.Owner} founded " +
                             $"{manufacturer.FoundingDate,-10:MMMM dd yyyy}");
    } 
}