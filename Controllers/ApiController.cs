using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedalsApi.Data;
using MedalsApi.Models;

namespace MedalsApi.Controllers;

[ApiController]
[Route("api/country")]
public class ApiController(MedalsDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IEnumerable<Country>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var countries = await db.Countries
            .OrderByDescending(c => c.Gold)
            .ThenByDescending(c => c.Silver)
            .ThenByDescending(c => c.Bronze)
            .ToListAsync();

        return Ok(countries);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<Country>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var country = await db.Countries.FindAsync(id);

        return country is null
            ? NotFound(new { error = $"Country with id {id} not found." })
            : Ok(country);
    }
    [HttpPost]
    [ProducesResponseType<Country>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateCountryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { error = "name is required." });

        bool exists = await db.Countries
            .AnyAsync(c => c.Name.ToLower() == dto.Name.Trim().ToLower());

        if (exists)
            return Conflict(new { error = $"A country named '{dto.Name}' already exists." });

        var country = new Country
        {
            Name   = dto.Name.Trim(),
            Gold   = Math.Max(0, dto.Gold),
            Silver = Math.Max(0, dto.Silver),
            Bronze = Math.Max(0, dto.Bronze),
        };

        db.Countries.Add(country);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = country.Id }, country);
    }

    // Delete
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var country = await db.Countries.FindAsync(id);

        if (country is null)
            return NotFound(new { error = $"Country with id {id} not found." });

        db.Countries.Remove(country);
        await db.SaveChangesAsync();

        return NoContent();
    }
}