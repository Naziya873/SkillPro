using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Dal;
using MyApp.Models;

namespace MyApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly MyAppDbContext _context;

        public AdminController(MyAppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Index() 
        {
            // getvalues from session 
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

            if (loggedInUser != null && loggedinuserRole == "Admin")
            {
                ViewBag.LoggedInUserId = loggedInUser;
                 
            }
            else
            {
                return RedirectToAction("Login", "User"); 
            }

            ViewBag.TotalUsers = _context.users.Count();
            ViewBag.TotalCourses = _context.courses.Count();
            ViewBag.TotalSubscribers = _context.subscriber.Count();
            ViewBag.TotalContentProviders = _context.contentprovider.Count();

            // Group Users by Role for Doughnut Chart
            var userRoles = _context.users
                .Include(u => u.role)
                .GroupBy(u => u.role.RoleName)
                .Select(g => new
                {
                    Role = g.Key,
                    Count = g.Count()
                }).ToList();

            ViewBag.UserRoles = userRoles;
            var myAppDbContext = _context.subsubscriptions.Include(s => s.payments).Include(s => s.subscription).Include(s => s.user);
            return View(myAppDbContext);
        }
        [HttpGet]
        public IActionResult ManageUsers()
        {
            var pendingUsers = _context.users.Include(u => u.role).Include(cp=>cp.contentProviders).Where(r=>r.role.RoleName!="Admin").ToList();
            return View(pendingUsers);
        }
        public ActionResult Approve(int id)
        {
            var user = _context.users.Find(id);
            if (user != null)
            {
                user.Status = true;
                _context.SaveChanges();
            }

            return RedirectToAction("ManageUsers");
        }
        public IActionResult DeactivateUser(int id)
        {
            var user = _context.users.Find(id);
            if (user != null)
            {
                user.Status = false;
                _context.SaveChanges();
            }

            return RedirectToAction("ManageUsers");

        }
        [HttpGet]
        public IActionResult Profile()
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");

            var admin = _context.users.Include(u => u.role)
                .FirstOrDefault(u => u.Email == loggedInUser && u.role.RoleName == "Admin");

            return View(admin);
        }
        // GET: Edit Profile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            var admin = await _context.users.FirstOrDefaultAsync(u => u.Email== loggedInUser && u.role.RoleName == "Admin");
            return View(admin);
            
        }

        // POST: Edit Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        
       
        public async Task<IActionResult> EditProfile(User updatedAdmin, string currentPassword, string newPassword, string confirmPassword,string Password)
        {
            var admin = await _context.users.FindAsync(updatedAdmin.Id);
           

            // Validate current password if trying to change it
            if (!string.IsNullOrEmpty(currentPassword) ||
                !string.IsNullOrEmpty(newPassword) ||
                !string.IsNullOrEmpty(confirmPassword))
            {
                if (admin.Password != currentPassword)
                {
                    ModelState.AddModelError("Password", "Current password is incorrect.");
                    return View(updatedAdmin);
                }

                if (newPassword != confirmPassword)
                {
                    ModelState.AddModelError("Password", "New password and confirm password do not match.");
                    return View(updatedAdmin);
                }

                admin.Password = newPassword;
            }

            // Update profile fields
            admin.FirstName = updatedAdmin.FirstName;
            admin.Email = updatedAdmin.Email;

            await _context.SaveChangesAsync();
            
            ViewBag.Message = "Profile updated successfully!";
            return View("ProfileUpdateMessage","Admin");


        }
        public IActionResult ReportDashBoard()
        {
            ViewBag.TotalUsers = _context.users.Count();
            ViewBag.TotalCourses = _context.courses.Count();
            ViewBag.TotalSubscribers = _context.subscriber.Count();
            ViewBag.TotalContentProviders = _context.contentprovider.Count();

            // Group Users by Role for Doughnut Chart
            var userRoles = _context.users
                .Include(u => u.role)
                .GroupBy(u => u.role.RoleName)
                .Select(g => new
                {
                    Role = g.Key,
                    Count = g.Count()
                }).ToList();

            ViewBag.UserRoles = userRoles;

            return View();
        }
    }


}

