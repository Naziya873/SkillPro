using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using MyApp.Dal;
using MyApp.Models;

namespace MyApp.Controllers
{
    public class UserController : Controller
    {
        private readonly MyAppDbContext _context;

        public UserController(MyAppDbContext context)
        {
            _context = context;
        }
       
        public IActionResult Login() // to return view
        {
            return View();
        }

        public IActionResult Logout()
        {

            HttpContext.Session.Remove("loggedinuser");
            HttpContext.Session.Remove("loggedinuserRole");

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult ValidateUser(User ul) // to validate user data
        {
            User x = _context.users.FirstOrDefault(u => u.Email.ToLower() == ul.Email.ToLower() &&
            u.Password == ul.Password);
            if (x == null)
            {
                return View("Login");
            }
            else
            {
                if(x.Status == true)
                {
                    // check for user's role type
                    Role r = _context.roles.Find(x.RoleId);
                    if (r != null)
                    {
                        if(r.RoleName == "Admin")
                        {
                            HttpContext.Session.SetString("loggedinuser", ul.Email);
                            HttpContext.Session.SetString("loggedinuserRole", "Admin");
                            return RedirectToAction("Index", "Admin");
                        }
                        else if(r.RoleName == "Subcriber")
                        {
                            HttpContext.Session.SetString("loggedinuser", ul.Email);
                            HttpContext.Session.SetString("loggedinuserRole", "Subscriber");
                            
                            return RedirectToAction("Index", "Subscribers");
                        }
                        else if(r.RoleName == "Provider")
                        {
                            HttpContext.Session.SetString("loggedinuser", ul.Email);
                            HttpContext.Session.SetString("loggedinuserRole", "Provider");
                            

                            return RedirectToAction("Index", "ContentProviders1");
                        }
                        else
                        {
                            return View("Login");
                        }
                    }
                    else
                    {
                        return View("Login");
                    }

                }
                else
                {
                    return View("Login"); // user status is not activate by admin
                }
            }
            return View();
        }

        [HttpGet]
        public IActionResult Register() // to return view
        {
            List<SelectListItem> rolesList = new List<SelectListItem>(); 
            foreach(Role r in _context.roles)
            {
                if(r.RoleName!="Admin")
                  rolesList.Add(new SelectListItem(r.RoleName, r.RoleId.ToString()));
            }
            ViewBag.RoleId = rolesList; 
            return View();
        }

        [HttpPost]
        public IActionResult Register(User u) // to save new user data
        {
            // check UserId
            // Check if UserId already exists
            var existingUser = _context.users.FirstOrDefault(x => x.UserId == u.UserId);

            if (existingUser == null)
            {
                // Set default status
                u.Status = false;

                if (ModelState.IsValid)
                {
                    

                    
                    
                    
                    // Now check RoleId and redirect accordingly
                    if (u.RoleId == 103) // Provider
                    {
                        _context.users.Add(u);
                        _context.SaveChanges();
                        TempData["NewUserId"] = u.Id;
                        return RedirectToAction("Create", "ContentProviders1");
                    }
                    else if (u.RoleId == 102) // Subscriber
                    {
                        u.Status=true;
                        _context.users.Add(u);
                        _context.SaveChanges();
                        TempData["NewUserId"] = u.Id;
                        return RedirectToAction("Create", "Subscribers");
                    }
                    else
                    {
                        // Default after registration
                        return RedirectToAction("Login");
                    }
                }
            }
            else
            {
                // Duplicate UserId
                ModelState.AddModelError("UserId", "UserId already in use.");
            }

            // Reload dropdown if ModelState fails
            ViewData["RoleId"] = new SelectList(_context.roles, "RoleId", "RoleName", u.RoleId);
            return View(u);
        }

        //public IActionResult Search(string searchString)
        //{
        //    List<Category> categories =_
        //}


        
    }
}
