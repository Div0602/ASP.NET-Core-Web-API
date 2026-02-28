using System.ComponentModel.DataAnnotations;

namespace CityInfo.API.Models
{
    public class PoIForCreationDto
    {
        [Required(ErrorMessage = "Name is required baby .")]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(20, ErrorMessage = "Description is required SAHI Se de betaaaa .")]
        public string? Description { get; set; }

    }
}
