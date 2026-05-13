using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyApp.Dal;
using MyApp.Models;

namespace MyApp.Controllers
{
    public class ContentProviders1Controller : Controller
    {
        private readonly MyAppDbContext _context;

        public ContentProviders1Controller(MyAppDbContext context)
        {
            _context = context;
        }

        // GET: ContentProviders1
        public async Task<IActionResult> Index()
        {

            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");
            if (loggedInUser != null && loggedinuserRole == "Provider")
            {
                ViewBag.LoggedInUserId = loggedInUser;

            }
            else
            {
                return RedirectToAction("Login", "User");
            }


            // //selects the id of loggedinuser using the email id
            var id = _context.users.Where(u => u.Email == loggedInUser).Select(s => s.Id).FirstOrDefault();


            // //selects the CPID of the loggedinuser using the above id
            var cpid = _context.contentprovider.Where(c => c.UserId == id).Select(s => s.CPId).FirstOrDefault();
            

            ViewBag.TotalCourses = _context.contentProvidercourse.Where(c=>c.CpId==cpid).Count();
            ViewBag.TotalCategories = _context.Category.Count();
            var myAppDbContext = _context.contentprovider.Include(c => c.user);
            return View(await myAppDbContext.ToListAsync());
        }

        // GET: ContentProviders1/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentProvider = await _context.contentprovider
                .Include(c => c.user)
                .FirstOrDefaultAsync(m => m.CPId == id);
            if (contentProvider == null)
            {
                return NotFound();
            }

            return View(contentProvider);
        }

        // GET: ContentProviders1/Create
        public IActionResult Create()
        {
            ViewBag.tempId = TempData["NewUserId"]; 
            
            return View();
        }

        // POST: ContentProviders1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CPId,CPExperience,UserId,SkillSet,Education,DateOfCreation")] ContentProvider contentProvider)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contentProvider);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.users, "Id", "Email", contentProvider.UserId);
            return View(contentProvider);
        }

        // GET: ContentProviders1/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentProvider = await _context.contentprovider.FindAsync(id);
            if (contentProvider == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.users, "Id", "Email", contentProvider.UserId);
            return View(contentProvider);
        }

        // POST: ContentProviders1/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CPId,CPExperience,UserId,SkillSet,Education,DateOfCreation")] ContentProvider contentProvider)
        {
            if (id != contentProvider.CPId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contentProvider);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContentProviderExists(contentProvider.CPId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.users, "Id", "Email", contentProvider.UserId);
            return View(contentProvider);
        }

        // GET: ContentProviders1/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentProvider = await _context.contentprovider
                .Include(c => c.user)
                .FirstOrDefaultAsync(m => m.CPId == id);
            if (contentProvider == null)
            {
                return NotFound();
            }

            return View(contentProvider);
        }

        // POST: ContentProviders1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contentProvider = await _context.contentprovider.FindAsync(id);
            if (contentProvider != null)
            {
                _context.contentprovider.Remove(contentProvider);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContentProviderExists(int id)
        {
            return _context.contentprovider.Any(e => e.CPId == id);
        }
        public IActionResult Profile()
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");

            var provider = _context.users.Include(u => u.role)
                .FirstOrDefault(u => u.Email == loggedInUser && u.role.RoleName == "Provider");

            return View(provider);
        }
       
        
       
        // GET: Edit Profile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            var admin = await _context.users.FirstOrDefaultAsync(u => u.Email == loggedInUser && u.role.RoleName == "Provider");
            return View(admin);

        }

        // POST: Edit Profile
        [HttpPost]
        [ValidateAntiForgeryToken]


        public async Task<IActionResult> EditProfile(User updatedAdmin, string currentPassword, string newPassword, string confirmPassword, string Password)
        {
            var admin = await _context.users.FindAsync(updatedAdmin.Id);
            //string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            //var admin = await _context.users.FirstOrDefaultAsync(u => u.Email == loggedInUser && u.role.RoleName == "Admin");
            //if (admin == null || admin.role == null || admin.role.RoleName!="Admin")
            //    return NotFound();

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
            return View("ProfileUpdateMessage", "ContentProvider1");


        }
        public IActionResult SelectCourses()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            foreach (Course c in _context.courses)
            {
                list.Add(new SelectListItem(c.CourseName, c.CourseId.ToString()));
            }
            ViewBag.CourseId = list;
            return View();
        }

        public IActionResult ReportDashBoard()
        {
            
            ViewBag.TotalCourses = _context.courses.Count();
            ViewBag.TotalCategories = _context.Category.Count();

            return View();
        }
    }


}
