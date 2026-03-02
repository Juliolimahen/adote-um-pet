using System.ComponentModel.DataAnnotations;

namespace AdoteUmPet.Api.Models;

public class Adocao
{
    public long Id { get; set; }

    [Required]
    public decimal Valor { get; set; }

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    public long? PetId { get; set; }
    public Pet? Pet { get; set; }
}
