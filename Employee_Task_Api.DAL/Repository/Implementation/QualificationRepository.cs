using Employee_DAL.Data;
using Employee_Task_Api.DAL.Models;
using Employee_Task_Api.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.DAL.Repository.Implementation
{
    public class QualificationRepository : IQualificationRepository
    {
        private readonly ApplicationDbContext _context;

        public QualificationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all qualifications by EmployeeId
        public async Task<IEnumerable<Qualification>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Qualifications
                .Where(q => q.EmployeeId == employeeId)
                .AsNoTracking()
                .ToListAsync();
        }

        // Get qualification by ID
        public async Task<Qualification> GetByIdAsync(int qualificationId)
        {
            return await _context.Qualifications
                .FirstOrDefaultAsync(q => q.QualificationId == qualificationId);
        }

        // Add qualification
        public async Task AddAsync(Qualification qualification)
        {
            await _context.Qualifications.AddAsync(qualification);
            await _context.SaveChangesAsync();
        }

        // Update qualification
        public async Task UpdateAsync(Qualification qualification)
        {
            _context.Qualifications.Update(qualification);
            await _context.SaveChangesAsync();
        }

        // Delete qualification
        public async Task DeleteAsync(int qualificationId)
        {
            var qualification = await _context.Qualifications.FindAsync(qualificationId);
            if (qualification != null)
            {
                _context.Qualifications.Remove(qualification);
                await _context.SaveChangesAsync();
            }
        }

        // Get all qualification lists
        public async Task<IEnumerable<QualificationList>> GetAllQualificationListsAsync()
        {
            return await _context.QualificationLists
                .AsNoTracking()
                .OrderBy(q => q.QualificationName)
                .ToListAsync();
        }

        // Get qualification list by ID
        public async Task<QualificationList> GetQualificationListByIdAsync(int id)
        {
            return await _context.QualificationLists
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.QualificationListId == id);
        }

        // Check if qualification list exists
        public async Task<bool> CheckQualificationListExistsAsync(int qualificationListId)
        {
            return await _context.QualificationLists
                .AnyAsync(q => q.QualificationListId == qualificationListId);
        }
    }
}
