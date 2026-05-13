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
    public class ContentProviderCoursesController : Controller
    {
        private readonly MyAppDbContext _context;

        public ContentProviderCoursesController(MyAppDbContext context)
        {
            _context = context;
        }

        // GET: ContentProviderCourses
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
            //selects the id of loggedinuser using the email id
            var id = _context.users.Where(u => u.Email == loggedInUser).Select(s => s.Id).FirstOrDefault();


            //selects the CPID of the loggedinuser using the above id
            var cpid = _context.contentprovider.Where(c => c.UserId == id).Select(s => s.CPId).FirstOrDefault();

            var myAppDbContext = _context.contentProvidercourse.Include(c => c.course).Include(cp=>cp.contentprovider).Where(c=>c.CpId==cpid);
            return View(await myAppDbContext.ToListAsync());
        }

        // GET: ContentProviderCourses/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentProviderCourse = await _context.contentProvidercourse
                .Include(c => c.course)
                .FirstOrDefaultAsync(m => m.ContentProviderCourseID == id);
            if (contentProviderCourse == null)
            {
                return NotFound();
            }

            return View(contentProviderCourse);
        }

        // GET: ContentProviderCourses/Create
        public IActionResult Create()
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
            //selects the id of loggedinuser using the email id
            var id = _context.users.Where(u => u.Email == loggedInUser).Select(s => s.Id).FirstOrDefault();


            //selects the CPID of the loggedinuser using the above id
            var cpid = _context.contentprovider.Where(c => c.UserId == id).Select(s => s.CPId).FirstOrDefault();

            ViewData["CpId"] = cpid;
            ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseName");
            
            return View();
        }

        // POST: ContentProviderCourses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
      
        public async Task<IActionResult> Create(int CPId, string CourseId)
        {
            // Generate combined key
            string cpcId = $"{CPId}_{CourseId}";

            // Check for duplicate
            if (_context.contentProvidercourse.Any(c => c.ContentProviderCourseID == cpcId))
            {
                HttpContext.Session.SetString("SelectedCourseId", CourseId);
                //TempData["SelectedCourseId"] = CourseId;
                return RedirectToAction("Index", "LessonsV1");
                
            }

            // Wrap everything inside ModelState.IsValid
            if (ModelState.IsValid)
            {
                var link = new ContentProviderCourse
                {
                    ContentProviderCourseID = cpcId,
                    CpId = CPId,
                    CourseId = CourseId
                };
                  _context.contentProvidercourse.Add(link);
                await _context.SaveChangesAsync();

                
                
            }
            var contentcpcid = TempData["cpid"];
            var contentid = CPId;

             HttpContext.Session.SetString("SelectedCourseId", CourseId);
            //TempData["SelectedCourseId"]=CourseId;
            //TempData.Keep("SelectedCourseId");
            // TempData["contentcourseid"] = _context.contentProvidercourse.Where(c => c.CpId == contentid).Where(c => c.CourseId == contentcpcid).Select(s => s.ContentProviderCourseID).FirstOrDefault();

            // Repopulate dropdowns if validation fails


            return RedirectToAction("Index", "LessonsV1");
        }
        // GET: ContentProviderCourses/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentProviderCourse = await _context.contentProvidercourse.FindAsync(id);
            if (contentProviderCourse == null)
            {
                return NotFound();
            }
            ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId", contentProviderCourse.CourseId);
            return View(contentProviderCourse);
        }

        // POST: ContentProviderCourses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("ContentProviderCourseID,CpId,CourseId")] ContentProviderCourse contentProviderCourse)
        {
            if (id != contentProviderCourse.ContentProviderCourseID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contentProviderCourse);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContentProviderCourseExists(contentProviderCourse.ContentProviderCourseID))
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
            ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId", contentProviderCourse.CourseId);
            return View(contentProviderCourse);
        }

        // GET: ContentProviderCourses/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentProviderCourse = await _context.contentProvidercourse
                .Include(c => c.course)
                .FirstOrDefaultAsync(m => m.ContentProviderCourseID == id);
            if (contentProviderCourse == null)
            {
                return NotFound();
            }

            return View(contentProviderCourse);
        }

        // POST: ContentProviderCourses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var contentProviderCourse = await _context.contentProvidercourse.FindAsync(id);
            if (contentProviderCourse != null)
            {
                _context.contentProvidercourse.Remove(contentProviderCourse);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContentProviderCourseExists(string id)
        {
            return _context.contentProvidercourse.Any(e => e.ContentProviderCourseID == id);
        }

        public IActionResult ViewContentProviderDetails(string id)
        {
           
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // Get all content provider-course mappings for the given course ID
            var cpcourses = _context.contentProvidercourse
                .Include(c => c.contentprovider)
                .ThenInclude(cp => cp.user)
                .Where(c => c.CourseId == id)
                .ToList();
            return View(cpcourses); // You should create a view to handle a list of providers
        }
        public IActionResult ViewContentProviderDetailsforloggedinuser(string id)
        {

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // Get all content provider-course mappings for the given course ID
            var cpcourses = _context.contentProvidercourse
                .Include(c => c.contentprovider)
                .ThenInclude(cp => cp.user)
                .Where(c => c.CourseId == id)
                .ToList();
            return View(cpcourses); // You should create a view to handle a list of providers
        }



    }


    }

