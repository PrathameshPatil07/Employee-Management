using System.ComponentModel.DataAnnotations;

namespace Employee_Task_Api.MVC.Models
{
    public class EmployeeVM
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please select Qualification.")]
        public int QualificationListId { get; set; }

        // ---------------- PERSONAL DETAILS ----------------

        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(50, ErrorMessage = "First Name cannot be more than 50 characters.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(50, ErrorMessage = "Last Name cannot be more than 50 characters.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 digits.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string Address { get; set; }


        // ---------------- LOCATION DETAILS ----------------

        [Required(ErrorMessage = "Select Country.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Select State.")]
        public int StateId { get; set; }

        [Required(ErrorMessage = "Select City.")]
        public int CityId { get; set; }


        // ---------------- PHOTO UPLOAD ----------------

        public string Photo { get; set; }

        public IFormFile PhotoFile { get; set; }


        // ---------------- DROPDOWN LISTS ----------------

        public List<CountryVM> Countries { get; set; } = new List<CountryVM>();
        public List<StateVM> States { get; set; } = new List<StateVM>();
        public List<CityVM> Cities { get; set; } = new List<CityVM>();

        // ---------------- QUALIFICATION DETAILS ----------------

        public List<QualificationVM> Qualifications { get; set; } = new List<QualificationVM>();

        [Required(ErrorMessage = "Select Qualification.")]
        public List<QualificationListVM> QualificationList { get; set; } = new List<QualificationListVM>();
    }
}
