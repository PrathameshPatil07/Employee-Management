using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.DAL.Models
{
    public class QualificationList
    {
        [Key]
        public int QualificationListId { get; set; }

        [Required, MaxLength(150)]
        public string QualificationName { get; set; }


        // ✅ Navigation (One-to-Many)
        public ICollection<Qualification> Qualifications { get; set; } = new List<Qualification>();
    }
}
