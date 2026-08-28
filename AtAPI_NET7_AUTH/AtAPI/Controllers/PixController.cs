using AtAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtAPI.Controllers;

public record PixRequest(int ContaOrigemId, string ChaveDestino, decimal Valor);

[Authorize]
[ApiController]
[Route("api/pix")]
public class PixController : ControllerBase
{
    private readonly PixService _service;
    public PixController(PixService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Post(PixRequest input)
    {
        var result = await _service.EnviarAsync(input.ContaOrigemId, input.ChaveDestino.Trim(), input.Valor);
        return result.Sucesso ? Ok(result) : BadRequest(result);
    }
}
