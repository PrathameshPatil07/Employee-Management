using Employee_Task_Api.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.DAL.Repository.Interface
{
    public interface ILocationRepository
    {
        Task<IEnumerable<Country>> GetAllCountriesAsync();
        Task<IEnumerable<State>> GetStatesByCountryAsync(string countryName);
        Task<IEnumerable<City>> GetCitiesByStateAsync(string countryName, string stateName);

    }
}
