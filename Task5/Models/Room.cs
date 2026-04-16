using System.ComponentModel.DataAnnotations;

namespace Task5.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [MinLength(1)]
    [RegularExpression(@".*\S.*")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [RegularExpression(@".*\S.*")]
    public string BuildingCode { get; set; } = string.Empty;

    public int Floor { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    public bool HasProjector { get; set; }

    public bool IsActive { get; set; }
}
