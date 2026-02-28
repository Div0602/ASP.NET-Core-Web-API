namespace CityInfo.API.Models
{
    public class CityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int NoOfPoI { get { return PoIDto.Count; } }

        public ICollection<PoIDto> PoIDto { get; set; } = new List<PoIDto>();


    }
}
