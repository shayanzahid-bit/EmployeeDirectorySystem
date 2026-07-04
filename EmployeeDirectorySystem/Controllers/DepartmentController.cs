using EmployeeDirectorySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeDirectorySystem.Controllers
{
    public class DepartmentController : Controller
    {
        EmployeeDb db = new EmployeeDb();
        // GET: Department
        public ActionResult Index()
        {
            var data = db.Departments.ToList();
            return View(data);
        }
        public ActionResult Create(Department dept1)
        {
            if (ModelState.IsValid)
            {
                Department dept = new Department();
                dept.DepartmentName = dept1.DepartmentName;
                db.Departments.Add(dept);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }   
        public ActionResult Edit (int Id)
        {
            var data = db.Departments.Find(Id);
            return View(data);
        }
        [HttpPost]
        public ActionResult Edit(Department dept)
        {
            if (ModelState.IsValid)
            {
                var data = db.Departments.Find(dept.DepartmentId);
                data.DepartmentName = dept.DepartmentName;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(dept);
        }
        public ActionResult Delete(int Id)
        {
            var data = db.Departments.Find(Id);
            return View(data);
        }
        [HttpPost]
        public ActionResult Delete(Department dept)
        {
            var data = db.Departments.Find(dept.DepartmentId);
            db.Departments.Remove(data);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}