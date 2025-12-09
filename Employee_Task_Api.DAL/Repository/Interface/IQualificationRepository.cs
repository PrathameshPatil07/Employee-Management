using Employee_Task_Api.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.DAL.Repository.Interface
{
    public interface IQualificationRepository
    {
        Task<IEnumerable<Qualification>> GetByEmployeeIdAsync(int employeeId);
        Task<Qualification> GetByIdAsync(int qualificationId);
        Task AddAsync(Qualification qualification);
        Task UpdateAsync(Qualification qualification);
        Task DeleteAsync(int qualificationId);
        Task<IEnumerable<QualificationList>> GetAllQualificationListsAsync();
        Task<QualificationList> GetQualificationListByIdAsync(int id);

        Task<bool> CheckQualificationListExistsAsync(int qualificationListId);
    }
}
