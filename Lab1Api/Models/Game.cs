using System.ComponentModel.DataAnnotations;

namespace Lab1Api.Models;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }
    public List<int> StudioIds { get; set; } = [];
    public List<int> TagIds { get; set; } = [];
}

public class GameDto
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Range(1970, 2027)]
    public int ReleaseYear { get; set; }

    [Range(0.0, 10.0)]
    public double Rating { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Гра повинна мати щонайменше одну студію-розробника.")]
    public List<int> StudioIds { get; set; } = [];

    [Required]
    public List<int> TagIds { get; set; } = [];
}