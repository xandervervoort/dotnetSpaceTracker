using System.ComponentModel.DataAnnotations;

namespace SpaceSystem.BL.Domain;

public class Planet : IValidatableObject
{
    public int PlanetId { get; set; }
    [Required] [MinLength(2)] public string Name { get; set; }

    [Range(1e23, 2e28, ErrorMessage = "mass must be between 1*10^23 kg and 2*10^28 kg")]
    public double Mass { get; set; }

    [DataType(DataType.Date)] public DateTime DiscoverDate { get; set; }
    [Required] public PlanetType PlanetType { get; set; }

    // associations
    public ICollection<Observation> Observations { get; set; }

    // constructor
    public Planet() {}
    public Planet(string name, double mass, DateTime discoverDate, PlanetType type,
        ICollection<Observation> observations = null)
    {
        Name = name;
        Mass = mass;
        DiscoverDate = discoverDate;
        PlanetType = type;
        Observations = observations ?? new List<Observation>();
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();

        if (DiscoverDate > DateTime.Now)
        {
            errors.Add(new ValidationResult($"{Name} cannot have a discover date in the future"));
        }

        if (DiscoverDate < new DateTime(1600, 1, 1))
        {
            errors.Add(new ValidationResult($"{Name} cannot have a discovery date before 1600"));
        }

        if (Double.IsNaN(Mass) || Double.IsInfinity(Mass))
        {
            errors.Add((new ValidationResult("Mass must be a valid option")));
        }

        return errors;
    }
}