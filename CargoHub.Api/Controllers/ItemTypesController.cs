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
}