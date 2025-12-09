using Employee_Task_Api.BLL.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Employee_Task_Api.BLL.Dto.LocationDTO;

namespace Employee_Task_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        // GET: api/Location/countries
        [HttpGet("countries")]
        public async Task<IActionResult> GetCountries()
        {
            var countries = await _locationService.GetAllCountriesAsync() ?? new List<CountryDTO>();
            return Ok(countries);
        }

        // GET: api/Location/states/{countryId}
        [HttpGet("states/{countryId}")]
        public async Task<IActionResult> GetStates(int countryId)
        {
            var states = await _locationService.GetStatesByCountryAsync(countryId) ?? new List<StateDTO>();
            return Ok(states);
        }

        // GET: api/Location/cities/{countryId}/{stateId}
        [HttpGet("cities/{countryId}/{stateId}")]
        public async Task<IActionResult> GetCities(int countryId, int stateId)
        {
            var cities = await _locationService.GetCitiesByStateAsync(stateId, countryId)
                          ?? new List<CityDTO>();

            return Ok(cities);
        }
    }
}
