using Lab1Api.Models;

namespace Lab1Api.Data;

public class InMemoryStorage
{
    private int _nextStudioId = 5;
    private int _nextTagId = 7;
    private int _nextGameId = 4;

    public Dictionary<int, Studio> Studios { get; } = new()
    {
        [1] = new Studio { Id = 1, Name = "GSC Game World", Country = "Ukraine", FoundedYear = 1995 },
        [2] = new Studio { Id = 2, Name = "4A Games", Country = "Ukraine", FoundedYear = 2006 },
        [3] = new Studio { Id = 3, Name = "Ubisoft Montreal", Country = "Canada", FoundedYear = 1997 },
        [4] = new Studio { Id = 4, Name = "Ubisoft Kyiv", Country = "Ukraine", FoundedYear = 2008 }
    };

    public Dictionary<int, Tag> Tags { get; } = new()
    {
        [1] = new Tag { Id = 1, Name = "FPS", Category = "Genre" },
        [2] = new Tag { Id = 2, Name = "Post-Apocalyptic", Category = "Theme" },
        [3] = new Tag { Id = 3, Name = "Atmospheric", Category = "User Tag" },
        [4] = new Tag { Id = 4, Name = "Open World", Category = "User Tag" },
        [5] = new Tag { Id = 5, Name = "Story Rich", Category = "User Tag" },
        [6] = new Tag { Id = 6, Name = "Co-op", Category = "Feature" }
    };

    public Dictionary<int, Game> Games { get; } = new()
    {
        [1] = new Game
        {
            Id = 1,
            Title = "S.T.A.L.K.E.R.: Shadow of Chernobyl",
            ReleaseYear = 2007,
            Rating = 8.8,
            StudioIds = [1],
            TagIds = [1, 2, 3]
        },
        [2] = new Game
        {
            Id = 2,
            Title = "Metro 2033",
            ReleaseYear = 2010,
            Rating = 8.6,
            StudioIds = [2],
            TagIds = [1, 2, 3, 5]
        },
        [3] = new Game
        {
            Id = 3,
            Title = "Far Cry 5",
            ReleaseYear = 2018,
            Rating = 8.2,
            StudioIds = [3, 4],
            TagIds = [1, 4, 6]
        }
    };

    public int GetNextStudioId() => _nextStudioId++;
    public int GetNextTagId() => _nextTagId++;
    public int GetNextGameId() => _nextGameId++;
}