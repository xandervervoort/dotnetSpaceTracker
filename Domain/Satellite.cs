using System.ComponentModel.DataAnnotations;

namespace SpaceSystem.BL.Domain;

public class Satellite : IValidatableObject
{
    public int SatelliteId { get; set; }
    [Required] [MinLength(2)] public string Name { get; set; }
    
    public bool IsOperational { get; set; }
    [DataType(DataType.Date)] public DateTime LaunchDate { get; set; }

    [Range(0, Double.MaxValue, ErrorMessage = "orbit period must be positive")]
    public double? OrbitPeriod { get; set; }

    // associations
    [Required] public Manufacturer Manufacturer { get; set; }
    public ICollection<Observation> Observations { get; set; }

    // constructor
    public Satellite() {}
    public Satellite(string name, bool isOperational, DateTime launchDate, Manufacturer manufacturer,
        double? orbitPeriod = null, ICollection<Observation> observations = null)
    {
        Name = name;
        IsOperational = isOperational;
        LaunchDate = launchDate;
        Manufacturer = manufacturer;
        OrbitPeriod = orbitPeriod;
        Observations = observations ?? new List<Observation>();
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();

        if (LaunchDate < new DateTime(1957, 10, 4))
        {
            errors.Add(new ValidationResult("Satellite can't be launched before The first satellite " +
                                            "was launched in (4/10/1957)"));
        }

        return errors;
    }
}