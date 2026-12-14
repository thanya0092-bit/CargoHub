using CargoHub.Api.Services;
using CargoHub.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CargoHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransferItemsController : ControllerBase
{
    private readonly ITransferItemService _transferItems;

    public TransferItemsController(ITransferItemService transferItems)
    {
        _transferItems = transferItems;
    }

    [HttpGet]
    public async Task<ActionResult<List<TransferItemDto>>> GetAll()
        => Ok(await _transferItems.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransferItemDto>> GetById(int id)
    {
        var transferItem = await _transferItems.GetByIdAsync(id);
        return transferItem is null ? NotFound() : Ok(transferItem);
    }

    [HttpPost]
    public async Task<ActionResult<TransferItemDto>> Create(CreateTransferItemDto dto)
    {
        var created = await _transferItems.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _transferItems.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}