using System.ComponentModel.DataAnnotations;

namespace ConvocationManagementSystem.Models;

public class Registration
{
    public int Id { get; set; }
    public int GraduateId { get; set; }
    public int ConvocationEventId { get; set; }

    [Required, StringLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime RegisteredOn { get; set; } = DateTime.Now;

    public Graduate? Graduate { get; set; }
    public ConvocationEvent? ConvocationEvent { get; set; }
}
