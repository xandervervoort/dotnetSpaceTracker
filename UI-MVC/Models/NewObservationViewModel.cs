using System.ComponentModel.DataAnnotations;
using SpaceSystem.BL.Domain;

namespace SpaceSystem.UI.MVC.Models;

public class NewObservationViewModel : IValidatableObject
{
    [Required]public Planet Planet { get; set; }
    [Required]public int SatelliteId { get; set; }
    public DateTime ObservationDate { get; set; }
    [Range(1,5)]public int Priority { get; set; }
    [Required] public ObservationType ObservationType { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (ObservationDate < new DateTime(1957, 10, 4))
        {
            errors.Add(new ValidationResult("Satellites can't be observing before the first satellite was " +
                                            "launched(4/10/1957)", [nameof(ObservationDate)]));
        }

        return errors;
    }
}