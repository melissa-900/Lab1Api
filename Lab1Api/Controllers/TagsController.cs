using Lab1Api.Data;
using Lab1Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab1Api.Controllers;

[ApiController]
[Route("api/tags")]
[Produces("application/json")]
public class TagsController : ControllerBase
{
    private readonly InMemoryStorage _storage;

    public TagsController(InMemoryStorage storage)
    {
        _storage = storage;
    }

    // GET: api/tags
    [HttpGet]
    [ProducesResponseType<IEnumerable<Tag>>(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Tag>> GetAll()
    {
        return Ok(_storage.Tags.Values);
    }

    // GET: api/tags/1
    [HttpGet("{id:int}")]
    [ProducesResponseType<Tag>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Tag> GetById(int id)
    {
        if (!_storage.Tags.TryGetValue(id, out var tag))
            return NotFound($"Tag with ID {id} was not found.");

        return Ok(tag);
    }

    // POST: api/tags
    [HttpPost]
    [ProducesResponseType<Tag>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Tag> Create([FromBody] TagDto dto)
    {
        var normalizedName = dto.Name.Trim();
        if (_storage.Tags.Values.Any(t => t.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase)))
            return Conflict($"Tag '{normalizedName}' already exists.");

        var tag = new Tag
        {
            Id = _storage.GetNextTagId(),
            Name = normalizedName,
            Category = dto.Category.Trim()
        };

        _storage.Tags[tag.Id] = tag;
        return CreatedAtAction(nameof(GetById), new { id = tag.Id }, tag);
    }

    // PUT: api/tags/1
    [HttpPut("{id:int}")]
    [ProducesResponseType<Tag>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Tag> Update(int id, [FromBody] TagDto dto)
    {
        if (!_storage.Tags.ContainsKey(id))
            return NotFound($"Tag with ID {id} was not found.");

        var normalizedName = dto.Name.Trim();
        if (_storage.Tags.Values.Any(t => t.Id != id && t.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase)))
            return Conflict($"Tag '{normalizedName}' already exists.");

        var updated = new Tag
        {
            Id = id,
            Name = normalizedName,
            Category = dto.Category.Trim()
        };

        _storage.Tags[id] = updated;
        return Ok(updated);
    }

    // DELETE: api/tags
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult DeleteAll()
    {
        _storage.Tags.Clear();
        foreach (var game in _storage.Games.Values)
            game.TagIds.Clear();

        return NoContent();
    }

    // DELETE: api/tags/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteById(int id)
    {
        if (!_storage.Tags.Remove(id))
            return NotFound($"Tag with ID {id} was not found.");

        foreach (var game in _storage.Games.Values)
            game.TagIds.Remove(id);

        return NoContent();
    }

    // GET: api/tags/1/games (all games with this tag)
    [HttpGet("{id:int}/games")]
    [ProducesResponseType<IEnumerable<Game>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<Game>> GetTagGames(int id)
    {
        if (!_storage.Tags.ContainsKey(id))
            return NotFound($"Tag with ID {id} was not found.");

        var games = _storage.Games.Values.Where(g => g.TagIds.Contains(id));
        return Ok(games);
    }
}