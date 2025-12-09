using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Dto
{
    public class QualificationDTO
    {
        public int? QualificationId { get; set; }

        public string? QualificationName { get; set; }

        [Required(ErrorMessage = "Passing year is required.")]
        [Range(1900, 2100)]
        public int PassingYear { get; set; }

        [Required(ErrorMessage = "Percentage is required.")]
        [Range(0, 100)]
        public decimal Percentage { get; set; }

        [Required(ErrorMessage = "College name is required.")]
        public string CollegeName { get; set; }

        // ✅ Store image file name or URL in DB
        public string? Image { get; set; }

        // ✅ Uploaded image file (not stored in DB directly)
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        [Required(ErrorMessage = "Employee ID is required.")]
        public int EmployeeId { get; set; }


        [Required(ErrorMessage = "Qualification list ID is required.")]
        [JsonIgnore]
        public int QualificationListId { get; set; }
    }
}
