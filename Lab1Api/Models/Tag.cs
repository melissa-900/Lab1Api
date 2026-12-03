using System.ComponentModel.DataAnnotations;

namespace Lab1Api.Models;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "User Tag";
}

public class TagDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(40, MinimumLength = 2)]
    public string Category { get; set; } = "User Tag";
}