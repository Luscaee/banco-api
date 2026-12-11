using Microsoft.AspNetCore.Mvc;

namespace banco_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgenciaController : ControllerBase
{
    private readonly IAgenciaService _service;

    public AgenciaController(IAgenciaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AgenciaResponseDto>>> Get([FromQuery] bool incluirInativas = false)
        => Ok(await _service.GetAllAsync(incluirInativas));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AgenciaResponseDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<AgenciaResponseDto>> Create(AgenciaRequestDto dto)
    {
        var criada = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new {id = criada.Id }, criada);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AgenciaResponseDto>> Update(int id, AgenciaRequestDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    [HttpPatch("{id:int}/desativar")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _service.DeactivateAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/ativar")]
    public async Task<IActionResult> Activate(int id)
    {
        await _service.ActivateAsync(id);
        return NoContent();
    }
}