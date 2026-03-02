using AdoteUmPet.Api.Dtos;
using AdoteUmPet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdoteUmPet.Api.Controllers;

[ApiController]
[Route("api/pets")]
public class PetController : ControllerBase
{
    private readonly PetService _petService;

    public PetController(PetService petService)
    {
        _petService = petService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PetResponse>>> FindAll()
    {
        var pets = await _petService.FindAllAsync();
        return Ok(pets);
    }

    [HttpPost]
    public async Task<ActionResult<PetResponse>> Create([FromBody] PetRequest request)
    {
        var pet = await _petService.CreateAsync(request);
        return CreatedAtAction(nameof(FindAll), new { id = pet.Id }, pet);
    }
}
