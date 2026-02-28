using System.ComponentModel.DataAnnotations;

namespace CityInfo.API.Models
{
    public class PoIforUpdateDto
    {
        [Required(ErrorMessage = "Name is required baby .")]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(20, ErrorMessage = "Description is required SAHI Se de betaaaa .")]
        public string? Description { get; set; }
    }
}
