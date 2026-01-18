using SpaceSystem.BL.Domain;

namespace SpaceSystem.UI.MVC.Models.Dtos;

public class ObservationDto
{
    public int Id { get; set; }
    public int PlanetId { get; set; }
    public int SatelliteId { get; set; }
    public DateTime ObservationDate { get; set; }
    public int Priority { get; set; }
    public ObservationType ObservationType { get; set; }
}