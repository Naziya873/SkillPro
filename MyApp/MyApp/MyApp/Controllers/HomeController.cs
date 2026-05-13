using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Dal;
using MyApp.Models;

namespace MyApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MyAppDbContext _context;

        public HomeController(ILogger<HomeController> logger,MyAppDbContext context)
        {
            _logger = logger;
            _context = context;
            
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}

        //Search using CourseName
        public IActionResult Index(string searchTerm)
        {

            List<Course> courses = new List<Course>();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                courses = _context.courses
                                .Include(c => c.category)
                                .Where(c => c.Status == true && c.CourseName.Contains(searchTerm)).ToList();
            }
            return View(courses);
            //var courses = _context.courses
            //                      .Include(c => c.category)
            //                      .Include(c => c.courseImage)
            //                      .Where(c => c.Status == true);

            //if (!string.IsNullOrWhiteSpace(searchTerm))
            //{
            //    courses = courses.Where(c => c.CourseName.Contains(searchTerm));
            //}

            //return View(courses.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
       
    }
}
