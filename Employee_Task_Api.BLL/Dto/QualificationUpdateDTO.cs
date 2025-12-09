using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Dto
{
    public class QualificationUpdateDTO
    {
        [Required]
        public int QualificationId { get; set; }

        [Required]
        public string QualificationName { get; set; }

        [Required, Range(1900, 2100)]
        public int PassingYear { get; set; }

        [Required, Range(0, 100)]
        public decimal Percentage { get; set; }

        [Required]
        public string CollegeName { get; set; }

        public string Image { get; set; }
    }
}
