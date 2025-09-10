using AspProject.Data;
using AspProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspProject.Controllers
{
    public class CategoriesController : Controller
    { 
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
             _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<Category> categories = _context.Categories.ToList();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction("Index", "Categories");
        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == Id);
           
            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
            return RedirectToAction("Index", "Categories");
        }
        [HttpGet]
        public IActionResult Delete(int Id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == Id);
            return View();
        }

        [HttpPost]
        public IActionResult Delete(Category category)
        {
            _context.Categories.Remove(category);
            _context.SaveChanges();
            return RedirectToAction("Index", "Categories");
        }
    }
}
