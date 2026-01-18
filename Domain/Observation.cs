using System.ComponentModel.DataAnnotations;

namespace SpaceSystem.BL.Domain;

public class Observation
{
    public int ObservationId { get; set; }
    
    // Navigation property's
    [Required] public Planet Planet { get; set; }
    [Required] public Satellite Satellite { get; set; }
    
    // Additional property's
    public DateTime ObservationDate { get; set; }
    public int Priority { get; set; }
    public ObservationType ObservationType { get; set; }
}