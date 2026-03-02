using AdoteUmPet.Api.Dtos;
using AdoteUmPet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdoteUmPet.Api.Controllers;

[ApiController]
[Route("api/adocoes")]
public class AdocaoController : ControllerBase
{
    private readonly AdocaoService _adocaoService;
    private readonly PetService _petService;

    public AdocaoController(AdocaoService adocaoService, PetService petService)
    {
        _adocaoService = adocaoService;
        _petService = petService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AdocaoResponse>>> FindAll()
    {
        var adocoes = await _adocaoService.FindAllAsync();
        return Ok(adocoes);
    }

    [HttpPost]
    public async Task<ActionResult<AdocaoResponse>> Create([FromBody] AdocaoRequest request)
    {
        if (!await _petService.ExistsAsync(request.PetId))
        {
            return BadRequest(new { Message = "Pet não encontrado" });
        }

        var adocao = await _adocaoService.CreateAsync(request);
        return CreatedAtAction(nameof(FindAll), new { id = adocao.Id }, adocao);
    }
}
