using Employee_Task_Api.BLL.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Services.Interface
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDTO>> GetAllAsync();
        Task<EmployeeDTO> GetByIdAsync(int id);
        Task<int> AddAsync(EmployeeDTO employeeDto);
        Task UpdateAsync(int id, EmployeeDTO employeeDto);
        Task DeleteAsync(int id);
    }
}
