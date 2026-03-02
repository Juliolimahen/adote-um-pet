using AdoteUmPet.Api.Data;
using AdoteUmPet.Api.Dtos;
using AdoteUmPet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AdoteUmPet.Api.Services;

public class PetService
{
    private readonly AppDbContext _context;

    public PetService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PetResponse>> FindAllAsync()
    {
        return await _context.Pets
            .Select(p => new PetResponse
            {
                Id = p.Id,
                Nome = p.Nome,
                Historia = p.Historia,
                Foto = p.Foto
            })
            .ToListAsync();
    }

    public async Task<PetResponse> CreateAsync(PetRequest request)
    {
        var pet = new Pet
        {
            Nome = request.Nome,
            Historia = request.Historia,
            Foto = request.Foto
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        return new PetResponse
        {
            Id = pet.Id,
            Nome = pet.Nome,
            Historia = pet.Historia,
            Foto = pet.Foto
        };
    }

    public async Task<bool> ExistsAsync(long id)
    {
        return await _context.Pets.AnyAsync(p => p.Id == id);
    }
}
