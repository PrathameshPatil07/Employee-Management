using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.DAL.Models
{
    public class Country
    {
        public int CountryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public ICollection<State> States { get; set; } = new List<State>();
    }
}
