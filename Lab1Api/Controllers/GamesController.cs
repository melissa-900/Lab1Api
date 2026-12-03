using Lab1Api.Data;
using Lab1Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab1Api.Controllers;

[ApiController]
[Route("api/games")]
[Produces("application/json")]
public class GamesController : ControllerBase
{
    private readonly InMemoryStorage _storage;

    public GamesController(InMemoryStorage storage)
    {
        _storage = storage;
    }

    // GET: api/games
    [HttpGet]
    [ProducesResponseType<IEnumerable<Game>>(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Game>> GetAll()
    {
        return Ok(_storage.Games.Values);
    }

    // GET: api/games/1
    [HttpGet("{id:int}")]
    [ProducesResponseType<Game>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Game> GetById(int id)
    {
        if (!_storage.Games.TryGetValue(id, out var game))
            return NotFound($"Game with ID {id} was not found.");

        return Ok(game);
    }

    // POST: api/games
    [HttpPost]
    [ProducesResponseType<Game>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Game> Create([FromBody] GameDto dto)
    {
        var studioIds = dto.StudioIds.Distinct().ToList();
        var missingStudioIds = studioIds.Where(sid => !_storage.Studios.ContainsKey(sid)).ToList();
        if (missingStudioIds.Count > 0)
            return NotFound($"Studios not found for IDs: {string.Join(", ", missingStudioIds)}.");

        var tagIds = dto.TagIds.Distinct().ToList();
        var missingTagIds = tagIds.Where(tid => !_storage.Tags.ContainsKey(tid)).ToList();
        if (missingTagIds.Count > 0)
            return NotFound($"Tags not found for IDs: {string.Join(", ", missingTagIds)}.");

        var game = new Game
        {
            Id = _storage.GetNextGameId(),
            Title = dto.Title.Trim(),
            ReleaseYear = dto.ReleaseYear,
            Rating = dto.Rating,
            StudioIds = studioIds,
            TagIds = tagIds
        };

        _storage.Games[game.Id] = game;
        return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
    }

    // PUT: api/games/1
    [HttpPut("{id:int}")]
    [ProducesResponseType<Game>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Game> Update(int id, [FromBody] GameDto dto)
    {
        if (!_storage.Games.ContainsKey(id))
            return NotFound($"Game with ID {id} was not found.");

        var studioIds = dto.StudioIds.Distinct().ToList();
        var missingStudioIds = studioIds.Where(sid => !_storage.Studios.ContainsKey(sid)).ToList();
        if (missingStudioIds.Count > 0)
            return NotFound($"Studios not found for IDs: {string.Join(", ", missingStudioIds)}.");

        var tagIds = dto.TagIds.Distinct().ToList();
        var missingTagIds = tagIds.Where(tid => !_storage.Tags.ContainsKey(tid)).ToList();
        if (missingTagIds.Count > 0)
            return NotFound($"Tags not found for IDs: {string.Join(", ", missingTagIds)}.");

        var updated = new Game
        {
            Id = id,
            Title = dto.Title.Trim(),
            ReleaseYear = dto.ReleaseYear,
            Rating = dto.Rating,
            StudioIds = studioIds,
            TagIds = tagIds
        };

        _storage.Games[id] = updated;
        return Ok(updated);
    }

    // DELETE: api/games
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult DeleteAll()
    {
        _storage.Games.Clear();
        return NoContent();
    }

    // DELETE: api/games/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteById(int id)
    {
        if (!_storage.Games.Remove(id))
            return NotFound($"Game with ID {id} was not found.");

        return NoContent();
    }

    // GET: api/games/3/studios (all developer studios for this game)
    [HttpGet("{id:int}/studios")]
    [ProducesResponseType<IEnumerable<Studio>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<Studio>> GetGameStudios(int id)
    {
        if (!_storage.Games.TryGetValue(id, out var game))
            return NotFound($"Game with ID {id} was not found.");

        var studios = game.StudioIds
            .Where(_storage.Studios.ContainsKey)
            .Select(sid => _storage.Studios[sid]);

        return Ok(studios);
    }

    // GET: api/games/1/tags (all tags assigned to this game)
    [HttpGet("{id:int}/tags")]
    [ProducesResponseType<IEnumerable<Tag>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<Tag>> GetGameTags(int id)
    {
        if (!_storage.Games.TryGetValue(id, out var game))
            return NotFound($"Game with ID {id} was not found.");

        var tags = game.TagIds
            .Where(_storage.Tags.ContainsKey)
            .Select(tid => _storage.Tags[tid]);

        return Ok(tags);
    }
}