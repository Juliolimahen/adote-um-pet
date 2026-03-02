using AdoteUmPet.Api.Data;
using AdoteUmPet.Api.Dtos;
using AdoteUmPet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AdoteUmPet.Api.Services;

public class AdocaoService
{
    private readonly AppDbContext _context;

    public AdocaoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AdocaoResponse>> FindAllAsync()
    {
        return await _context.Adocoes
            .Include(a => a.Pet)
            .Select(a => new AdocaoResponse
            {
                Id = a.Id,
                Email = a.Email,
                Valor = a.Valor,
                Pet = a.Pet != null ? new PetResponse
                {
                    Id = a.Pet.Id,
                    Nome = a.Pet.Nome,
                    Historia = a.Pet.Historia,
                    Foto = a.Pet.Foto
                } : null
            })
            .ToListAsync();
    }

    public async Task<AdocaoResponse> CreateAsync(AdocaoRequest request)
    {
        var adocao = new Adocao
        {
            Email = request.Email,
            Valor = request.Valor,
            PetId = request.PetId
        };

        _context.Adocoes.Add(adocao);
        await _context.SaveChangesAsync();

        await _context.Entry(adocao).Reference(a => a.Pet).LoadAsync();

        return new AdocaoResponse
        {
            Id = adocao.Id,
            Email = adocao.Email,
            Valor = adocao.Valor,
            Pet = adocao.Pet != null ? new PetResponse
            {
                Id = adocao.Pet.Id,
                Nome = adocao.Pet.Nome,
                Historia = adocao.Pet.Historia,
                Foto = adocao.Pet.Foto
            } : null
        };
    }
}
