using Lab1Api.Data;
using Lab1Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab1Api.Controllers;

[ApiController]
[Route("api/studios")]
[Produces("application/json")]
public class StudiosController : ControllerBase
{
    private readonly InMemoryStorage _storage;

    public StudiosController(InMemoryStorage storage)
    {
        _storage = storage;
    }

    // GET: api/studios
    [HttpGet]
    [ProducesResponseType<IEnumerable<Studio>>(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Studio>> GetAll()
    {
        return Ok(_storage.Studios.Values);
    }

    // GET: api/studios/1
    [HttpGet("{id:int}")]
    [ProducesResponseType<Studio>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Studio> GetById(int id)
    {
        if (!_storage.Studios.TryGetValue(id, out var studio))
            return NotFound($"Studio with ID {id} was not found.");

        return Ok(studio);
    }

    // POST: api/studios
    [HttpPost]
    [ProducesResponseType<Studio>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Studio> Create([FromBody] StudioDto dto)
    {
        var studio = new Studio
        {
            Id = _storage.GetNextStudioId(),
            Name = dto.Name.Trim(),
            Country = dto.Country.Trim(),
            FoundedYear = dto.FoundedYear
        };

        _storage.Studios[studio.Id] = studio;
        return CreatedAtAction(nameof(GetById), new { id = studio.Id }, studio);
    }

    // PUT: api/studios/1
    [HttpPut("{id:int}")]
    [ProducesResponseType<Studio>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Studio> Update(int id, [FromBody] StudioDto dto)
    {
        if (!_storage.Studios.ContainsKey(id))
            return NotFound($"Studio with ID {id} was not found.");

        var updated = new Studio
        {
            Id = id,
            Name = dto.Name.Trim(),
            Country = dto.Country.Trim(),
            FoundedYear = dto.FoundedYear
        };

        _storage.Studios[id] = updated;
        return Ok(updated);
    }

    // DELETE: api/studios
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult DeleteAll()
    {
        _storage.Studios.Clear();
        foreach (var game in _storage.Games.Values)
            game.StudioIds.Clear();

        return NoContent();
    }

    // DELETE: api/studios/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteById(int id)
    {
        if (!_storage.Studios.Remove(id))
            return NotFound($"Studio with ID {id} was not found.");

        foreach (var game in _storage.Games.Values)
            game.StudioIds.Remove(id);

        return NoContent();
    }

    // GET: api/studios/1/games (all games developed by this studio)
    [HttpGet("{id:int}/games")]
    [ProducesResponseType<IEnumerable<Game>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<Game>> GetStudioGames(int id)
    {
        if (!_storage.Studios.ContainsKey(id))
            return NotFound($"Studio with ID {id} was not found.");

        var games = _storage.Games.Values.Where(g => g.StudioIds.Contains(id));
        return Ok(games);
    }
}