using System.ComponentModel.DataAnnotations;
namespace train.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string BuildingCode { get; set; } = string.Empty;

    [Required]
    public int Floor { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Pojemność musi być większa od zera.")]
    public int Capacity { get; set; }

    [Required]
    public bool HasProjector { get; set; }

    [Required]
    public bool IsActive { get; set; }
}