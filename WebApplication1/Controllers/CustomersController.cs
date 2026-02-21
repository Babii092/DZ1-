using CustomersApi.Models;
using CustomersApi.Storage;
using Microsoft.AspNetCore.Mvc;

namespace CustomersApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly CustomersStorage _storage;

    public CustomersController(CustomersStorage storage)
    {
        _storage = storage;
    }


    [HttpGet]
    public ActionResult<List<Customer>> GetAllSortedByName()
    {
        var customers = _storage.GetAll()
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .ToList();

        return Ok(customers);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Customer> GetById(int id)
    {
        var customer = _storage.GetById(id);
        if (customer is null) return NotFound();
        return Ok(customer);
    }


    [HttpGet("born-after-2000")]
    public ActionResult<List<Customer>> GetBornAfter2000()
    {
        var customers = _storage.GetAll()
            .Where(c => c.BirthDate.Year > 2000)
            .OrderBy(c => c.BirthDate)
            .ToList();

        return Ok(customers);
    }


    [HttpPost]
    public ActionResult<Customer> Add([FromBody] CustomerCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Name is required.");

        var created = _storage.Add(new Customer
        {
            Name = dto.Name.Trim(),
            Email = dto.Email?.Trim() ?? "",
            BirthDate = dto.BirthDate
        });

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var ok = _storage.Delete(id);
        if (!ok) return NotFound();
        return NoContent();
    }


    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] CustomerUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Name is required.");

        var ok = _storage.Update(id, new Customer
        {
            Name = dto.Name.Trim(),
            Email = dto.Email?.Trim() ?? "",
            BirthDate = dto.BirthDate
        });

        if (!ok) return NotFound();
        return NoContent();
    }

    [HttpPatch("{id:int}/birth-year")]
    public IActionResult UpdateBirthYear(int id, [FromBody] UpdateBirthYearDto dto)
    {
        if (dto.BirthYear < 1900 || dto.BirthYear > DateTime.UtcNow.Year)
            return BadRequest("BirthYear is invalid.");

        var ok = _storage.UpdateBirthYear(id, dto.BirthYear);
        if (!ok) return NotFound();
        return NoContent();
    }


    [HttpDelete("many")]
    public IActionResult DeleteMany([FromBody] DeleteManyDto dto)
    {
        if (dto.Ids is null || dto.Ids.Length == 0)
            return BadRequest("Ids is required.");

        var (deleted, notFound) = _storage.DeleteMany(dto.Ids);

        return Ok(new
        {
            deleted,
            notFound
        });
    }


    [HttpGet("unique-names")]
    public ActionResult<string[]> GetUniqueNames()
    {
        var names = _storage.GetAll()
            .Select(c => c.Name?.Trim())
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n)
            .ToArray()!;

        return Ok(names);
    }
}