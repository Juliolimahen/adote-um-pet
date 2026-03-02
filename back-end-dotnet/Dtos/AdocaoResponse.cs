namespace AdoteUmPet.Api.Dtos;

public class AdocaoResponse
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public PetResponse? Pet { get; set; }
}
