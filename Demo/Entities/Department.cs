using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Entities
{
    internal class Department
    {
        public int Id { get; set; }
        public string DeptName { get; set; }
        public int ManagerId { get; set; }
        public Employee Manager { get; set; } // Navigational Property

    }
}
