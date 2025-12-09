using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.DAL.Models
{
    public class Qualification
    {

        [Key]
        public int QualificationId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        // ✅ Foreign Key for QualificationList
        [Required]
        public int QualificationListId { get; set; }

        [Required]
        public string QualificationName { get; set; }

        [Required]
        [Range(1900, 2100)]
        public int PassingYear { get; set; }

        [Required]
        [Range(0, 100)]
        public decimal Percentage { get; set; }

        [Required]
        public string CollegeName { get; set; }

        public string? Image { get; set; }

        // ✅ Navigation Properties
        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }

        [ForeignKey(nameof(QualificationListId))]
        public QualificationList QualificationList { get; set; }
    }
}
