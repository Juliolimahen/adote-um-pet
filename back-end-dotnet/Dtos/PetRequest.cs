using System.ComponentModel.DataAnnotations;

namespace AdoteUmPet.Api.Dtos;

public class PetRequest
{
    [Required]
    [StringLength(255, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [StringLength(255, MinimumLength = 3)]
    public string Historia { get; set; } = string.Empty;

    [Required]
    [Url]
    [StringLength(255)]
    public string Foto { get; set; } = string.Empty;
}
