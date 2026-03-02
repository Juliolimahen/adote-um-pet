namespace AdoteUmPet.Api.Dtos;

public class PetResponse
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Historia { get; set; } = string.Empty;
    public string Foto { get; set; } = string.Empty;
}
