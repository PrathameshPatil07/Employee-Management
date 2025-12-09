using Employee_Task_Api.BLL.Dto;
using Employee_Task_Api.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Services.Interface
{
    public interface IQualificationService
    {
        Task<IEnumerable<QualificationList>> GetAllQualificationListsAsync();
        Task<QualificationList> GetQualificationListByIdAsync(int id);
        Task<IEnumerable<QualificationDTO>> GetByEmployeeIdAsync(int employeeId);
        Task<QualificationDTO> GetByIdAsync(int qualificationId);
        Task<int> AddAsync(QualificationDTO qualification);
        Task UpdateAsync(int qualificationId, QualificationDTO qualification);
        Task DeleteAsync(int qualificationId);
    }
}
