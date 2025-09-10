using AspProject.Data;
using AspProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspProject.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<employee> employees = _context.Employees.ToList();
            return View(employees);
        }
    }
}
