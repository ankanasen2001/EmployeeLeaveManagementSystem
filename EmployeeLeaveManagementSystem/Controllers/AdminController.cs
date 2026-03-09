using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Dashboard()
        {
            ViewBag.TotalEmployees = _context.Employees.Count();
            ViewBag.PendingLeaves = _context.LeaveRequests.Count(x => x.Status == "Pending");

            return View();
        }

        public IActionResult Employees()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        public IActionResult AddEmployee()
        {
            var model = new AddEmployee { Role = "Employee", IsActive = true };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddEmployee(AddEmployee emp)
        {

            if (!ModelState.IsValid)
            {
                return View(emp);
            }
            var employeeEntity = new Employee
            {
                Name = emp.Name,
                Email = emp.Email,
                Password = emp.Password,
                Role = emp.Role,
                IsActive = emp.IsActive
            };

            _context.Employees.Add(employeeEntity);
            _context.SaveChanges();

            return RedirectToAction("Employees");
        }

        public IActionResult LeaveRequests()
        {
            var leaves = _context.LeaveRequests.Include(l => l.Employee).ToList();
            return View(leaves);
        }

        public IActionResult Approve(int id)
        {
            var leave = _context.LeaveRequests.Find(id);
            leave.Status = "Approved";

            _context.SaveChanges();

            return RedirectToAction("LeaveRequests");
        }

        public IActionResult Reject(int id)
        {
            var leave = _context.LeaveRequests.Find(id);
            leave.Status = "Rejected";

            _context.SaveChanges();

            return RedirectToAction("LeaveRequests");
        }
        public IActionResult EditEmployee(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // POST: save edits
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditEmployee(Employee model)
        {
            // Allow leaving password blank to keep current password
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                // Remove password from model state so validation doesn't require it
                ModelState.Remove(nameof(model.Password));
            }
            if (!ModelState.IsValid) return View(model);

            var emp = _context.Employees.Find(model.Id);
            if (emp == null) return NotFound();

            emp.Name = model.Name;
            emp.Email = model.Email;
            // update password only if provided to avoid clearing it accidentally
            if (!string.IsNullOrWhiteSpace(model.Password))
                emp.Password = model.Password;
            emp.Role = model.Role;
            emp.IsActive = model.IsActive;

            _context.SaveChanges();
            return RedirectToAction("Employees");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();

            emp.IsActive = !emp.IsActive;
            _context.SaveChanges();
            return RedirectToAction("Employees");
        }
    }
}