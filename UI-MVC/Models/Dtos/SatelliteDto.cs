using System.ComponentModel.DataAnnotations;

namespace SpaceSystem.UI.MVC.Models.Dtos;

public class SatelliteDto
{
    public int Id { get; set; }
    [Required] public string Name { get; set; }
    public bool IsOperational { get; set; }
    public DateTime LaunchDate { get; set; }
    public double? OrbitPeriod { get; set; }
}