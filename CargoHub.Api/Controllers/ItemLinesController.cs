using CargoHub.Api.Dtos;
using CargoHub.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemLinesController : ControllerBase
{
    private readonly IItemLineService _itemLines;

    public ItemLinesController(IItemLineService itemLines)
    {
        _itemLines = itemLines;
    }

    [HttpGet]
    public async Task<ActionResult<List<ItemLineDto>>> GetAll()
        => Ok(await _itemLines.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItemLineDto>> GetById(int id)
    {
        var itemLine = await _itemLines.GetByIdAsync(id);
        return itemLine is null ? NotFound() : Ok(itemLine);
    }

    [HttpPost]
    public async Task<ActionResult<ItemLineDto>> Create(CreateItemLineDto dto)
    {
        var created = await _itemLines.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _itemLines.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ItemLineDto>> Update(int id, UpdateItemLineDto dto)
    {
        var updated = await _itemLines.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }
}