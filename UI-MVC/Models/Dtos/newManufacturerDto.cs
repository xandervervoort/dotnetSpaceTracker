using System.ComponentModel.DataAnnotations;

namespace SpaceSystem.UI.MVC.Models.Dtos;

public class newManufacturerDto
{
    [Required] public string Name { get; set; }
    [Required] public string Abbreviation { get; set; }
    [Required] public string Owner { get; set; }
    public DateTime FoundingDate { get; set; }
}
