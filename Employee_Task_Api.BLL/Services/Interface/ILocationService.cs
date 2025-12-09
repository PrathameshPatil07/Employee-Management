using Employee_Task_Api.BLL.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Services.Interface
{
    public interface ILocationService
    {
        Task<IEnumerable<LocationDTO.CountryDTO>> GetAllCountriesAsync();
        Task<IEnumerable<LocationDTO.StateDTO>> GetStatesByCountryAsync(int countryId);
        Task<IEnumerable<LocationDTO.CityDTO>> GetCitiesByStateAsync(int stateId, int countryId);
    }
}
