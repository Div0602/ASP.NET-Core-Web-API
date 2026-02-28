using AutoMapper;
using CityInfo.API.Entities;
using CityInfo.API.Interfaces;
using CityInfo.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CityInfo.API.Controllers
{
    [Route("api/cities/{cityId}/poi")]
    [ApiController]
    public class PoIController : ControllerBase
    {

        public readonly ILogger<PoIController> _logger;
        public readonly IMailService _mailService;
        private readonly ICityInfoRepos _cityInfoRepos;
        private readonly IMapper _mapper;
        public PoIController(ILogger<PoIController> logger, IMailService localMailService, ICityInfoRepos cityInfoRepos, IMapper mapper)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mailService = localMailService ?? throw new ArgumentNullException(nameof(localMailService));
            _cityInfoRepos = cityInfoRepos ?? throw new ArgumentNullException(nameof(cityInfoRepos));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PoIDto>>> GetPoIAsync(int cityId)
        {
            if(!await _cityInfoRepos.CityExistsAsync(cityId))
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            var poiEntities = await _cityInfoRepos.GetPointsOfInterestForCityAsync(cityId);
            return Ok(_mapper.Map<IEnumerable<PoIDto>>(poiEntities));
        }

        [HttpGet("{pointOfInterestId}", Name = "GetPointOfInterest")]
        public async Task<ActionResult<PoIDto>> GetPoI(int cityId, int pointOfInterestId)
        {
            if(!await _cityInfoRepos.CityExistsAsync(cityId))
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            var poi = await _cityInfoRepos.GetPointsOfInterestForCityAsync(cityId, pointOfInterestId);

            if (poi == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<PoIDto>(poi));
        }

        [HttpPost]
        public async Task<ActionResult<PoIDto>> CreatePoIAsync(int cityId, PoIForCreationDto poi)
        {
            if (!await _cityInfoRepos.CityExistsAsync(cityId))
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            var finalPoI = _mapper.Map<Entities.PointOfInterest>(poi);

            if (finalPoI == null)
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            await _cityInfoRepos.AddPointOfInterestForCityAsync(cityId, finalPoI);

            await _cityInfoRepos.SaveChangesAsync();

            var createdFinalPoI = _mapper.Map<PoIDto>(finalPoI);

            return CreatedAtRoute("GetPointOfInterest", 
                new {cityId, pointOfInterestId = createdFinalPoI.Id },
                createdFinalPoI);
        }

        [HttpPut("{PoiId}")]
        public async Task<ActionResult<PoIDto>> UpdatePoI(int cityId, int PoiId, PoIforUpdateDto poi)
        {
            if (!await _cityInfoRepos.CityExistsAsync(cityId))
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            var existingPoiEntity = await _cityInfoRepos.GetPointsOfInterestForCityAsync(cityId, PoiId);

            if (existingPoiEntity == null)
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }
            _mapper.Map(poi, existingPoiEntity);

            await _cityInfoRepos.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{PoiId}")]
        public async Task<ActionResult<PoIDto>> PartiallyUpdatePoI(int cityId, int PoiId, JsonPatchDocument<PoIforUpdateDto> patchDocument)
        {
            if (!await _cityInfoRepos.CityExistsAsync(cityId))
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            var existingPoiEntity = await _cityInfoRepos.GetPointsOfInterestForCityAsync(cityId, PoiId);

            if (existingPoiEntity == null)
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            var poiToPatch = _mapper.Map<PoIforUpdateDto>(existingPoiEntity);

            patchDocument.ApplyTo(poiToPatch, ModelState);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!TryValidateModel(poiToPatch))
            {
                return BadRequest(ModelState);
            }

            _mapper.Map(poiToPatch, existingPoiEntity);

            await _cityInfoRepos.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{PoiId}")]
        public async Task<ActionResult> DeletePoI(int cityId, int PoiId)
        {
            if (!await _cityInfoRepos.CityExistsAsync(cityId))
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            var existingPoiEntity = await _cityInfoRepos.GetPointsOfInterestForCityAsync(cityId, PoiId);

            if (existingPoiEntity == null)
            {
                _logger.LogInformation($"City with id {cityId} was not found when accessing points of interest.");
                return NotFound();
            }

            await _cityInfoRepos.DeletePointOfInterestAsync(existingPoiEntity);

            await _cityInfoRepos.SaveChangesAsync();

            _mailService.Send("Point of interest deleted.",
                $"Point of interest {existingPoiEntity.Name} with id {existingPoiEntity.Id} was deleted.");
            return NoContent();
        }
    }   
}
