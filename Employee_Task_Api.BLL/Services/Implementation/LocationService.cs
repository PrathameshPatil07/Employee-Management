using Employee_Task_Api.BLL.Dto;
using Employee_Task_Api.BLL.Services.Interface;
using Employee_Task_Api.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Services.Implementation
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;


        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<IEnumerable<LocationDTO.CountryDTO>> GetAllCountriesAsync()
        {
            var countries = await _locationRepository.GetAllCountriesAsync();
            return countries.Select(c => new LocationDTO.CountryDTO
            {
                CountryId = c.CountryId,
                Name = c.Name
            });
        }

        public async Task<IEnumerable<LocationDTO.StateDTO>> GetStatesByCountryAsync(int countryId)
        {
            var countries = await _locationRepository.GetAllCountriesAsync();
            var country = countries.FirstOrDefault(c => c.CountryId == countryId);
            if (country == null)
                return new List<LocationDTO.StateDTO>();

            var states = await _locationRepository.GetStatesByCountryAsync(country.Name);

            return states.Select(s => new LocationDTO.StateDTO
            {
                StateId = s.StateId,
                Name = s.Name,
                CountryId = countryId
            });
        }

        public async Task<IEnumerable<LocationDTO.CityDTO>> GetCitiesByStateAsync(int stateId, int countryId)
        {
            var countries = await _locationRepository.GetAllCountriesAsync();
            var country = countries.FirstOrDefault(c => c.CountryId == countryId);
            if (country == null)
                return new List<LocationDTO.CityDTO>();

            var states = await _locationRepository.GetStatesByCountryAsync(country.Name);
            var state = states.FirstOrDefault(s => s.StateId == stateId);
            if (state == null)
                return new List<LocationDTO.CityDTO>();

            var cities = await _locationRepository.GetCitiesByStateAsync(country.Name, state.Name);

            return cities.Select(c => new LocationDTO.CityDTO
            {
                CityId = c.CityId,
                Name = c.Name,
                StateId = stateId
            });
        }

    }
}
