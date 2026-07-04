using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace EmployeeDirectorySystem.Models
{
    public class EmployeeDb : DbContext
    {
        public EmployeeDb() : base("Data Source=LAPTOP-U8404AJ6\\SQLEXPRESS;Initial Catalog=EmployeeDirectorySystem;Integrated Security=True;TrustServerCertificate=True")
        {
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}