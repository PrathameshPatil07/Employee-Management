using Employee_Task_Api.BLL.Dto;
using Employee_Task_Api.BLL.Services.Interface;
using Employee_Task_Api.DAL.Models;
using Employee_Task_Api.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Services.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<EmployeeDTO>> GetAllAsync()
        {
            var employees = await _repo.GetAllAsync();

            return employees.Select(e => new EmployeeDTO
            {
                EmployeeId = e.EmployeeId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                Address = e.Address,
                CountryId = e.CountryId,
                StateId = e.StateId,
                CityId = e.CityId,
                Photo = e.Photo,
                Qualifications = e.Qualifications?.Select(q => new QualificationDTO
                {
                    QualificationId = q.QualificationId,
                    QualificationName = q.QualificationName,
                    PassingYear = q.PassingYear,
                    Percentage = q.Percentage,
                    CollegeName = q.CollegeName,
                    Image = q.Image
                }).ToList() ?? new List<QualificationDTO>()
            }).ToList();
        }

        public async Task<EmployeeDTO> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;

            return new EmployeeDTO
            {
                EmployeeId = e.EmployeeId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                Address = e.Address,
                CountryId = e.CountryId,
                StateId = e.StateId,
                CityId = e.CityId,
                Photo = e.Photo,
                Qualifications = e.Qualifications?.Select(q => new QualificationDTO
                {
                    QualificationId = q.QualificationId,
                    QualificationName = q.QualificationName,
                    PassingYear = q.PassingYear,
                    Percentage = q.Percentage,
                    CollegeName = q.CollegeName,
                    Image = q.Image
                }).ToList() ?? new List<QualificationDTO>()
            };
        }

        public async Task<int> AddAsync(EmployeeDTO dto)
        {
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                CountryId = dto.CountryId,
                StateId = dto.StateId,
                CityId = dto.CityId,
                Photo = dto.Photo,
                Qualifications = dto.Qualifications?.Select(q => new Qualification
                {
                    QualificationName = q.QualificationName,
                    PassingYear = q.PassingYear,
                    Percentage = q.Percentage,
                    CollegeName = q.CollegeName,
                    Image = q.Image
                }).ToList()
            };

            return await _repo.AddAsync(employee);
        }

        public async Task UpdateAsync(int id, EmployeeDTO dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return;

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.Email = dto.Email;
            existing.Phone = dto.Phone;
            existing.Address = dto.Address;
            existing.CountryId = dto.CountryId;
            existing.StateId = dto.StateId;
            existing.CityId = dto.CityId;
            existing.Photo = dto.Photo;

            await _repo.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
