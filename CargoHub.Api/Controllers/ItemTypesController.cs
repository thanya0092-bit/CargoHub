using CargoHub.Api.Dtos;
using CargoHub.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemTypesController : ControllerBase
{
    private readonly IItemTypeService _itemTypes;

    public ItemTypesController(IItemTypeService itemTypes)
    {
        _itemTypes = itemTypes;
    }

    [HttpGet]
    public async Task<ActionResult<List<ItemTypeDto>>> GetAll()
        => Ok(await _itemTypes.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItemTypeDto>> GetById(int id)
    {
        var itemType = await _itemTypes.GetByIdAsync(id);
        return itemType is null ? NotFound() : Ok(itemType);
    }

    [HttpPost]
    public async Task<ActionResult<ItemTypeDto>> Create(CreateItemTypeDto dto)
    {
        var created = await _itemTypes.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ItemTypeDto>> Update(int id, UpdateItemTypeDto dto)
    {
        var updated = await _itemTypes.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _itemTypes.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}