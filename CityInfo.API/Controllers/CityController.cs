using AutoMapper;
using CityInfo.API.Interfaces;
using CityInfo.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CityInfo.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/cities")]
    //[ApiVersion(default)]
    public class CityController: ControllerBase

    {
        private readonly ICityInfoRepos _cityInfoRepos;
        private readonly IMapper _mapper;
        const int maxCitiesPageSize = 20;

        public CityController(ICityInfoRepos cityInfoRepos, IMapper mapper)
        {
            _cityInfoRepos = cityInfoRepos ?? throw new ArgumentNullException(nameof(cityInfoRepos));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityWithoutPoIDto>>> GetCities(string? name, string? searchQuery,
            int pageNumber= 1, int pageSize= 10)
        {
            if (pageSize > maxCitiesPageSize)
            {
                pageSize = maxCitiesPageSize;
            }

            var (cityEntities, paginationMetadata) = await _cityInfoRepos.GetCitiesAsync(name, searchQuery, pageNumber, pageSize);

            Response.Headers.Append("X-Pagination", System.Text.Json.JsonSerializer.Serialize(paginationMetadata));

            return Ok(_mapper.Map<IEnumerable<CityWithoutPoIDto>>(cityEntities));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="includePoI"></param>
        /// <returns></returns>

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCity(int id, bool includePoI= false)
        {
            var cityToReturn = await _cityInfoRepos.GetCityAsync(id, includePoI);

            if (cityToReturn == null)
            {
                return NotFound();
            }

            if (includePoI)
            {
                return Ok(_mapper.Map<CityDto>(cityToReturn));
            }

            return Ok(_mapper.Map<CityWithoutPoIDto>(cityToReturn));
        }
    }
}
