using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EmployeeDirectorySystem.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        [Required]
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Designation { get; set; }
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
    }
}