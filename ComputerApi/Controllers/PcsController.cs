using ComputerApi.DTOs;
using ComputerApi.Exceptions;
using ComputerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComputerApi.Controllers;

[Route("api/pcs")]
[ApiController]
public class PcsController : ControllerBase
{
    private readonly IDbService _dbService;

    public PcsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _dbService.GetAllPcsAsync();
        return Ok(result);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        try
        {
            var result = await _dbService.GetPcWithComponentsByIdAsync(id);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePcDto dto)
    {
        var created = await _dbService.AddPcAsync(dto);
        return CreatedAtAction(nameof(GetComponents), new { id = created.Id }, created);
    }

    [Route("{id}")]
    [HttpPut]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePcDto dto)
    {
        try
        {
            await _dbService.UpdatePcAsync(id, dto);
            return Ok();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [Route("{id}")]
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _dbService.RemovePcByIdAsync(id);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}
