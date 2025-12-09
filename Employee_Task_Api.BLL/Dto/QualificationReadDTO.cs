using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Dto
{
    public class QualificationReadDTO
    {
        public int QualificationId { get; set; }
        public string QualificationName { get; set; }
        public int PassingYear { get; set; }
        public decimal Percentage { get; set; }
        public string CollegeName { get; set; }
        public string ImageUrl { get; set; }
    }
}
