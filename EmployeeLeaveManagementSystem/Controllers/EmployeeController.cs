using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Models;
using EmployeeLeaveManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");

            ViewBag.Total = _context.LeaveRequests.Count(x => x.EmployeeId == userId);

            ViewBag.Pending = _context.LeaveRequests.Count(x =>
                x.EmployeeId == userId && x.Status == "Pending");

            return View();
        }

        public IActionResult ApplyLeave()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ApplyLeave(LeaveRequest model)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");

            bool overlap = _context.LeaveRequests.Any(x =>
                x.EmployeeId == userId &&
                model.FromDate <= x.ToDate &&
                model.ToDate >= x.FromDate);
            if (overlap)
            {
                ModelState.AddModelError(string.Empty, "Leave dates overlap!");
                return View(model);
            }

            model.EmployeeId = userId;
            model.Status = "Pending";

            _context.LeaveRequests.Add(model);
            _context.SaveChanges();

            return RedirectToAction("MyLeaves");
        }

        public IActionResult MyLeaves()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");

            var leaves = _context.LeaveRequests
                .Include(x => x.Employee)
                .Where(x => x.EmployeeId == userId)
                .ToList();

            return View(leaves);
        }
    }
}