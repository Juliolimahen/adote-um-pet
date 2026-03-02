using System.ComponentModel.DataAnnotations;

namespace AdoteUmPet.Api.Models;

public class Pet
{
    public long Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Historia { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Foto { get; set; } = string.Empty;
}
