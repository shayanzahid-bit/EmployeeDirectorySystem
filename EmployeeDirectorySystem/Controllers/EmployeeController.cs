using EmployeeDirectorySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace EmployeeDirectorySystem.Controllers
{
    public class EmployeeController : Controller
    {
        EmployeeDb db = new EmployeeDb();
        // GET: Employee
        public ActionResult Index(string search, int page = 1)
        {
            int pageSize = 5;
            var employees = db.Employees
                             .Include(e => e.Department);

            if (!string.IsNullOrEmpty(search))
            {
                employees = employees.Where(e => e.FullName.Contains(search));
            }

            var result = employees.OrderBy(e => e.FullName)
                              .Skip((page - 1) * pageSize)
                              .Take(pageSize)
                              .ToList();

            ViewBag.Page = page;
            return View(result);
        }
        public ActionResult Create()
        {
            ViewBag.DepartmentId = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
            return View();
        }
        [HttpPost]
        public ActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                db.Employees.Add(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DepartmentId = new SelectList(
                db.Departments,
                "DepartmentId",
                "DepartmentName",
                employee.DepartmentId
            );

            return View(employee);
        }
        public ActionResult Edit(int Id)
        {
            ViewBag.DepartmentId = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
            var data = db.Employees.Find(Id);
            return View(data);
        }
        [HttpPost]
        public ActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                db.Entry(employee).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DepartmentId = new SelectList(
            db.Departments,
            "DepartmentId",
            "DepartmentName",
            employee.DepartmentId
            );
            return View(employee);
        }
        public ActionResult Delete(int Id)
        {
            var data = db.Employees.Find(Id);
            return View(data);
        }
        [HttpPost]
        public ActionResult Delete(Employee employee)
        {
            var data = db.Employees.Find(employee.EmployeeId);
            db.Employees.Remove(data);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Details(int Id)
        {
            var employee = db.Employees.Include(e => e.Department).FirstOrDefault(e => e.EmployeeId == Id);
            return View(employee);
        }  

    }
}