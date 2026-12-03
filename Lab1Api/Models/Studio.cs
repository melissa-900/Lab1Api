using System.ComponentModel.DataAnnotations;

namespace Lab1Api.Models;

public class Studio
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int FoundedYear { get; set; }
}

public class StudioDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Country { get; set; } = string.Empty;

    [Range(1950, 2026)]
    public int FoundedYear { get; set; }
}