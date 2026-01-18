using System.ComponentModel.DataAnnotations;


namespace SpaceSystem.UI.MVC.Models;

public class NewSatelliteViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Name is required")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters long")]
    public string Name { get; set; }
    
    public bool IsOperational{get; set;}
    
    [Required(ErrorMessage = "Launch Date is required")]
    [DataType(DataType.Date)]
    public DateTime LaunchDate { get; set; }
    
    [Range(0, Double.MaxValue, ErrorMessage = "orbit period must be positive")]
    public double? OrbitPeriod { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();

        if (LaunchDate < new DateTime(1957, 10, 4))
        {
            errors.Add(new ValidationResult("Satellite can't be launched before The first satellite " +
                                            "was launched in (4/10/1957)", [nameof(LaunchDate)]));
        }

        return errors;
    }
}