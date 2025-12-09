using System.ComponentModel.DataAnnotations;

namespace Employee_Task_Api.MVC.Models
{
    public class QualificationVM
    {
        public int QualificationId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public int? QualificationListId { get; set; }

        [Required, MaxLength(150)]
        public string QualificationName { get; set; }

        [Required, Range(1900, 2100)]
        public int PassingYear { get; set; }

        [Required, Range(0, 100)]
        public decimal Percentage { get; set; }

        [Required, MaxLength(200)]
        public string CollegeName { get; set; }

        public string Image { get; set; }

        public IFormFile ImageFile { get; set; }
    }
}
