using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.DAL.Models
{
    public class State
    {
        public int StateId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public int CountryId { get; set; }
        public Country Country { get; set; }

        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
