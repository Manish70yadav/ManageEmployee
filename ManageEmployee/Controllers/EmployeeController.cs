using ManageEmployee.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManageEmployee.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDbContext _Db;

        public EmployeeController(EmployeeDbContext context)
        {
            this._Db = context;
        }
        public async Task<IActionResult> Index()
        {
            var employees=await _Db.Employees.ToListAsync();
            return View(employees);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee Obj)
        {
            if (ModelState.IsValid)
            {
                _Db.Add(Obj);
                await _Db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee added successfully!";
                return RedirectToAction("Index"); 
            }
            return View(Obj);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _Db.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);  
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Employee Obj)
        {
            if (id!= Obj.Emp_Id)
            {
                return NotFound();
            }
            if(ModelState.IsValid)
            {
                _Db.Update(Obj);
                await _Db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee updated successfully!";
                return RedirectToAction("Index");
            }
            return View(Obj);
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _Db.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _Db.Employees.FindAsync(id);
            if (employee != null)
            {
                _Db.Employees.Remove(employee);
                await _Db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Employee not found!";
            }
            return RedirectToAction("Index");
        }
    }
}
