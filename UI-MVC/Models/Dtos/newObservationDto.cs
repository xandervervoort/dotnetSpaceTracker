using SpaceSystem.BL.Domain;

namespace SpaceSystem.UI.MVC.Models.Dtos;

public class NewObservationDto
{
    public DateTime ObservationDate { get; set; } 
    public int Priority { get; set; }
    public ObservationType ObservationType { get; set; }
}