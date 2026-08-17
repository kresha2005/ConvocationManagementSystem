using System.ComponentModel.DataAnnotations;

namespace ConvocationManagementSystem.Models;

public class Graduate
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(50)]
    public string StudentNumber { get; set; } = "";

    [Required, StringLength(100)]
    public string Program { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    public ICollection<Guest> Guests { get; set; } = new List<Guest>();
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
