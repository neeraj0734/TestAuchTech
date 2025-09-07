using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TestAuchTech.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Did  { get; set; }
        public string Salary { get; set; }
        public DateTime Joindate { get; set; }
        public bool IsActive { get; set; }
    }


}