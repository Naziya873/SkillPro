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
    public class SubscribersController : Controller
    {
        private readonly MyAppDbContext _context;

        public SubscribersController(MyAppDbContext context)
        {
            _context = context;
        }

        // GET: Subscribers
        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm)
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

            if (loggedInUser != null && loggedinuserRole == "Subscriber")
            {
                ViewBag.LoggedInUserId = loggedInUser;
                // returns Index.cshtml + _Layout.cshtml
            }
            else
            {
                return RedirectToAction("Login", "User"); // Login.cshtml + _Layout.cshtml
            }
            // view for if the subscription is taken 
            var loggedinid = _context.users.Where(u => u.Email == loggedInUser).Select(s => s.Id).FirstOrDefault();

            //get the status from subsubscription using above id
            var status = _context.subsubscriptions.Where(i => i.Id == loggedinid).Select(s => s.Status).FirstOrDefault();
            if (status == true)
            {
                List<Course> coursess = new List<Course>();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    coursess = _context.courses
                                    .Include(c => c.category)
                                    .Where(c => c.Status == true && c.CourseName.Contains(searchTerm)).ToList();
                }
                return View("SubscriptionHome",coursess);

            }


            List<Course> courses = new List<Course>();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                courses = _context.courses
                                .Include(c => c.category)
                                .Where(c => c.Status == true && c.CourseName.Contains(searchTerm)).ToList();
            }
            return View(courses);
        }

        // GET: Subscribers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subscriber = await _context.subscriber
                .FirstOrDefaultAsync(m => m.SubscriberId == id);
            if (subscriber == null)
            {
                return NotFound();
            }

            return View(subscriber);
        }

        // GET: Subscribers/Create
        public IActionResult Create()
        {
            ViewBag.tempId = TempData["NewUserId"];
            return View();
        }

        // POST: Subscribers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( Subscriber subscriber)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subscriber);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(subscriber);
        }

        // GET: Subscribers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subscriber = await _context.subscriber.FindAsync(id);
            if (subscriber == null)
            {
                return NotFound();
            }
            return View(subscriber);
        }

        // POST: Subscribers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SubscriberId,Id,Gender,JoinedOn")] Subscriber subscriber)
        {
            if (id != subscriber.SubscriberId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subscriber);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubscriberExists(subscriber.SubscriberId))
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
            return View(subscriber);
        }

        // GET: Subscribers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subscriber = await _context.subscriber
                .FirstOrDefaultAsync(m => m.SubscriberId == id);
            if (subscriber == null)
            {
                return NotFound();
            }

            return View(subscriber);
        }

        // POST: Subscribers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subscriber = await _context.subscriber.FindAsync(id);
            if (subscriber != null)
            {
                _context.subscriber.Remove(subscriber);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SubscriberExists(int id)
        {
            return _context.subscriber.Any(e => e.SubscriberId == id);
        }
        public IActionResult Profile()
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");

            var admin = _context.users.Include(u => u.role)
                .FirstOrDefault(u => u.Email == loggedInUser && u.role.RoleName == "Subcriber");

            return View(admin);
        }



        // GET: Edit Profile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            var admin = await _context.users.FirstOrDefaultAsync(u => u.Email == loggedInUser && u.role.RoleName == "Subcriber");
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
            return View("ProfileUpdateMessage", "ContentProvider");


        }
    }
}
