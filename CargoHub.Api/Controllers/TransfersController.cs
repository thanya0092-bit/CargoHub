using CargoHub.Api.Dtos;
using CargoHub.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransfersController : ControllerBase
{
    private readonly ITransferService _transfers;

    public TransfersController(ITransferService transfers)
    {
        _transfers = transfers;
    }

    [HttpGet]
    public async Task<ActionResult<List<TransferDto>>> GetAll()
        => Ok(await _transfers.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransferDto>> GetById(int id)
    {
        var transfer = await _transfers.GetByIdAsync(id);
        return transfer is null ? NotFound() : Ok(transfer);
    }
}