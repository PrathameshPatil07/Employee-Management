using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Task_Api.BLL.Dto
{
    public class LocationDTO
    {
        public class CountryDTO
        {
            public int CountryId { get; set; }
            public string Name { get; set; }
        }

        public class StateDTO
        {
            public int StateId { get; set; }
            public string Name { get; set; }
            public int CountryId { get; set; }
        }

        public class CityDTO
        {
            public int CityId { get; set; }
            public string Name { get; set; }
            public int StateId { get; set; }
        }

    }
}
