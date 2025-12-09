using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Dto
{
    public class EmployeeDTO
    {
        public int EmployeeId { get; set; }
        [Required, MaxLength(100)]

        public int QualificationListId { get; set; }
        public string FirstName { get; set; }

        [Required, MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        public int CountryId { get; set; }

        [Required]
        public int StateId { get; set; }

        [Required]
        public int CityId { get; set; }

        [MaxLength(255)]
        public string Address { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, Phone]
        public string Phone { get; set; }

        public string Photo { get; set; } // ✅ only string

        public List<QualificationDTO> Qualifications { get; set; } = new();
    }
}
