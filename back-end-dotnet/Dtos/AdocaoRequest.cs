using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AdoteUmPet.Api.Dtos;

public class AdocaoRequest
{
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Range(10, 100)]
    public decimal Valor { get; set; }

    [Required]
    [Range(1, long.MaxValue)]
    [JsonPropertyName("pet_id")]
    public long PetId { get; set; }
}
