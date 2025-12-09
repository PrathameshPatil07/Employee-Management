using Employee_Task_Api.DAL.Models;
using Employee_Task_Api.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Employee_Task_Api.DAL.Repository.Implementation
{
    public class LocationRepository : ILocationRepository
    {
        private readonly HttpClient _httpClient;

        public LocationRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<Country>> GetAllCountriesAsync()
        {
            var response = await _httpClient.GetAsync("https://countriesnow.space/api/v0.1/countries/positions");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<List<Country>>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Assign unique CountryIds (if API doesn't provide IDs)
            int id = 1;
            if (result?.Data != null)
            {
                foreach (var country in result.Data)
                    country.CountryId = id++;
            }

            return result?.Data ?? new List<Country>();
        }

        public async Task<IEnumerable<State>> GetStatesByCountryAsync(string countryName)
        {
            var payload = new { country = countryName };
            var json = JsonSerializer.Serialize(payload);

            var response = await _httpClient.PostAsync(
                "https://countriesnow.space/api/v0.1/countries/states",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<ApiResponse<StatesWrapper>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Assign unique StateIds
            int id = 1;
            if (result?.Data?.States != null)
                foreach (var state in result.Data.States)
                    state.StateId = id++;

            return result?.Data?.States ?? new List<State>();
        }

        // ✅ Get cities by state name + country name (required by API)
        public async Task<IEnumerable<City>> GetCitiesByStateAsync(string countryName, string stateName)
        {
            var payload = new
            {
                country = countryName,
                state = stateName
            };

            var json = JsonSerializer.Serialize(payload);

            var response = await _httpClient.PostAsync(
                "https://countriesnow.space/api/v0.1/countries/state/cities",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<ApiResponse<List<string>>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            int id = 1;
            var cities = result?.Data?.Select(c => new City
            {
                CityId = id++,
                Name = c
            }).ToList() ?? new List<City>();

            return cities;
        }

        private class ApiResponse<T>
        {
            public bool Error { get; set; }
            public string Msg { get; set; }
            public T Data { get; set; }
        }

        private class StatesWrapper
        {
            public List<State> States { get; set; } = new List<State>();
        }


    }
}
