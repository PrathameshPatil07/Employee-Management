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
    public class QualificationService : IQualificationService
    {
        private readonly IQualificationRepository _repo;

        public QualificationService(IQualificationRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<QualificationDTO>> GetByEmployeeIdAsync(int employeeId)
        {
            var list = await _repo.GetByEmployeeIdAsync(employeeId);
            return list.Select(q => new QualificationDTO
            {
                QualificationId = q.QualificationId,
                QualificationName = q.QualificationName,
                PassingYear = q.PassingYear,
                Percentage = q.Percentage,
                CollegeName = q.CollegeName,
                Image = q.Image,
                EmployeeId = q.EmployeeId,
                QualificationListId = q.QualificationListId
            }).ToList();
        }

        public async Task<QualificationDTO> GetByIdAsync(int id)
        {
            var q = await _repo.GetByIdAsync(id);
            if (q == null) return null;

            return new QualificationDTO
            {
                QualificationId = q.QualificationId,
                QualificationName = q.QualificationName,
                PassingYear = q.PassingYear,
                Percentage = q.Percentage,
                CollegeName = q.CollegeName,
                Image = q.Image,
                EmployeeId = q.EmployeeId,
                QualificationListId = q.QualificationListId
            };
        }

        public async Task<int> AddAsync(QualificationDTO dto)
        {
            var qList = await _repo.GetQualificationListByIdAsync(dto.QualificationListId);
            if (qList == null)
                throw new System.Exception($"Invalid QualificationListId {dto.QualificationListId}");

            var entity = new Qualification
            {
                QualificationName = qList.QualificationName, // Auto-set name
                PassingYear = dto.PassingYear,
                Percentage = dto.Percentage,
                CollegeName = dto.CollegeName,
                Image = dto.Image,
                EmployeeId = dto.EmployeeId,
                QualificationListId = dto.QualificationListId
            };

            await _repo.AddAsync(entity);
            return entity.QualificationId;
        }

        public async Task UpdateAsync(int qualificationId, QualificationDTO dto)
        {
            var entity = await _repo.GetByIdAsync(qualificationId);
            if (entity == null) return;

            var qList = await _repo.GetQualificationListByIdAsync(dto.QualificationListId);
            if (qList == null)
                throw new System.Exception($"Invalid QualificationListId {dto.QualificationListId}");

            entity.QualificationName = qList.QualificationName;
            entity.PassingYear = dto.PassingYear;
            entity.Percentage = dto.Percentage;
            entity.CollegeName = dto.CollegeName;
            entity.Image = dto.Image;
            entity.EmployeeId = dto.EmployeeId;
            entity.QualificationListId = dto.QualificationListId;

            await _repo.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }

        public async Task<IEnumerable<QualificationList>> GetAllQualificationListsAsync()
        {
            return await _repo.GetAllQualificationListsAsync();
        }

        public async Task<QualificationList> GetQualificationListByIdAsync(int id)
        {
            return await _repo.GetQualificationListByIdAsync(id);
        }
    }
}
