using System.ComponentModel.DataAnnotations;

namespace ConvocationManagementSystem.Models;

public class Guest
{
    public int Id { get; set; }
    public int GraduateId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(50)]
    public string Relationship { get; set; } = "";

    public Graduate? Graduate { get; set; }
}
