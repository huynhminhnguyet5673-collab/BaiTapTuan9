using LTweb09_QLNS.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;

namespace LTweb09_QLNS.Controllers
{
    public class EmployeeController : Controller
    {
        private Model1 db = new Model1();

        // GET: Employee/Create
        public ActionResult Create
        {
            get
            {
                // Dropdown giới tính tĩnh
                ViewBag.GenderList = new SelectList(new[]
                {
            new { Value = "Nam", Text = "Nam" },
            new { Value = "Nữ", Text = "Nữ" }
        }, "Value", "Text");

                // Dropdown phòng ban lấy từ DB
                ViewBag.DeptId = new SelectList(db.tblDeparments.ToList(), "DeptId", "Name");

                return View();
            }
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create1(tblEmloyee employee)
        {
            if (ModelState.IsValid)
            {
                db.tblEmloyees.Add(employee);
                db.SaveChanges();
                return RedirectToAction("Index"); // quay về danh sách
            }

            // Nếu lỗi validation, load lại dropdown
            ViewBag.GenderList = new SelectList(new[]
            {
            new { Value = "Nam", Text = "Nam" },
            new { Value = "Nữ", Text = "Nữ" }
        }, "Value", "Text", employee.Gender);

            ViewBag.DeptId = new SelectList(db.tblDeparments.ToList(), "DeptId", "Name", employee.DeptId);

            return View(employee);
        }


        // ------------------ INDEX ------------------
        public ActionResult Index()
        {
            var employees = db.tblEmloyees.Include(e => e.tblDeparment).ToList();
            return View(employees);
        }

        // ------------------ DETAILS ------------------
        public ActionResult Details(int id)
        {
            var emp = db.tblEmloyees.Find(id);
            if (emp == null)
                return HttpNotFound();
            return View(emp);
        }


        // ------------------ EDIT ------------------
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var emp = db.tblEmloyees.Find(id);
            if (emp == null)
                return HttpNotFound();
            LoadDropDowns(emp);
            return View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(tblEmloyee emp)
        {
            if (ModelState.IsValid)
            {
                db.Entry(emp).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadDropDowns(emp);
            return View(emp);
        }

        // ------------------ DELETE ------------------
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var emp = db.tblEmloyees.Find(id);
            if (emp == null)
                return HttpNotFound();
            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var emp = db.tblEmloyees.Find(id);
            db.tblEmloyees.Remove(emp);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ------------------ SUPPORT FUNCTION ------------------
        private void LoadDropDowns(tblEmloyee emp = null)
        {
            ViewBag.GenderList = new SelectList(new[] {
                new { Value="Nam", Text="Nam" },
                new { Value="Nữ", Text="Nữ" }
            }, "Value", "Text", emp?.Gender);

            ViewBag.DeptList = new SelectList(db.tblDeparments.ToList(), "DeptId", "Name", emp?.DeptId);
        }

        // GET: Employee
       
    }
}