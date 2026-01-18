using System.ComponentModel.DataAnnotations;

namespace SpaceSystem.BL.Domain;

public class Manufacturer
{
    public int ManufacturerId { get; set; }
    [Required] [MinLength(2)] public string Name { get; set; }
    
    [MaxLength(7)] public string Abbreviation { get; set; }
    [Required] public string Owner { get; set; }
    
    public DateTime FoundingDate { get; set; }

    // associations
    public ICollection<Satellite> ProducedSatellites { get; set; }

    // constructor
    public Manufacturer(){}
    public Manufacturer(string name, string owner, DateTime foundingDate,
        string abbreviation = "", ICollection<Satellite> producedSatellites = null)
    {
        Name = name;
        Owner = owner;
        FoundingDate = foundingDate;
        Abbreviation = abbreviation;
        ProducedSatellites = producedSatellites ?? new List<Satellite>();
    }
}