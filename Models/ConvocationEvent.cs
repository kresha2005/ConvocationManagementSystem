using System.ComponentModel.DataAnnotations;

namespace ConvocationManagementSystem.Models;

public class ConvocationEvent
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = "";

    [Required]
    public DateTime EventDate { get; set; }

    [Required, StringLength(150)]
    public string Location { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
