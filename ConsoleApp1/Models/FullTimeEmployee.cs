using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session4.Models
{
    public class FullTimeEmployee : Employee
    {
        public DateOnly StartDate { get; set; }
        public decimal Salary { get; set; }
    }
}
