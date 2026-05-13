using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using MyApp.Dal;
using MyApp.Models;

namespace MyApp.Controllers
{
    public class LessonsV1Controller : Controller
    {
        private readonly MyAppDbContext _context;

        public LessonsV1Controller(MyAppDbContext context)
        {
            _context = context;
        }

        // GET: LessonsV1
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
            var id = _context.users.Where (u=>u.Email==loggedInUser ).Select (s=>s.Id).FirstOrDefault();


           // //selects the CPID of the loggedinuser using the above id
            var cpid =  _context.contentprovider.Where(c=>c.UserId == id).Select(s=>s.CPId).FirstOrDefault();

           // //fetch the course id of the above contentproviderid
            var cpcourseId = _context.contentProvidercourse.Where(c => c.CpId == cpid).Select(s => s.CourseId).ToList();

           // //fetch the courseids from cpcourse
          var courseid=_context.contentProvidercourse.Where(c=>cpcourseId.Contains(c.CourseId)).Select(s=>s.CourseId).ToList();
            //get the selected course id from cpcourses
            var SelectedCourseId = HttpContext.Session.GetString("SelectedCourseId");
            //get lessons from those courseid 
            var lesson =  _context.lessons.Where(l => l.CourseId==SelectedCourseId).Where(u=>u.Id==id).Include(l => l.course).Include(l => l.user);
           // // fetch the course names from courses using above courseid
           //var coursename=_context.courses.Where(c => courseid.Contains(c.CourseId)).Select(s=>s.CourseName).ToList();

           // var clist = _context.courses.Where(c => courseid.Contains(c.CourseId));


           // List<SelectListItem> list = new List<SelectListItem>();

             

           // foreach(Course c   in clist )
           // {
           //         list.Add(new SelectListItem(c.CourseId, c.CourseName));    
           // }
            // with the above courseid and coursename prepare collection of selectlistitem
            
            // assign it to viewbag variable

            
            
            //ViewBag.CourseId = list;

            return View(await lesson.ToListAsync());
        }

        // GET: LessonsV1/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lesson = await _context.lessons
                .Include(l => l.course)
                .Include(l => l.user)
                .FirstOrDefaultAsync(m => m.LessonId == id);
            if (lesson == null)
            {
                return NotFound();
            }

            return View(lesson);
        }

        // GET: LessonsV1/Create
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

            //fetch the course id of the above contentproviderid
            var cpcourseId = _context.contentProvidercourse.Where(c => c.CpId == cpid).Select(s => s.CourseId).ToList();

            //fetch the courseids from cpcourse
            var courseid = _context.contentProvidercourse.Where(c => cpcourseId.Contains(c.CourseId)).Select(s => s.CourseId).ToList();


            // fetch the course names from courses using above courseid
            var coursename = _context.courses.Where(c => courseid.Contains(c.CourseId)).Select(s => s.CourseName).ToList();

            var clist = _context.courses.Where(c => courseid.Contains(c.CourseId));


            List<SelectListItem> list = new List<SelectListItem>();



            foreach (Course c in clist)
            {
                list.Add(new SelectListItem(c.CourseName, c.CourseId.ToString()));
            }
            // with the above courseid and coursename prepare collection of selectlistitem

            // assign it to viewbag variable

            var myAppDbContext = _context.lessons.Include(l => l.course).Include(l => l.user);
            ViewBag.CourseId = list;



            ViewData["Id"] = id;
             
            //ViewBag.SelectedCourseId = SelectedCourseId;
            return View();
        }

        // POST: LessonsV1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LessonTitle,LessonDescription,VideoPath,CreatedAt,videoFile")] Lesson lesson)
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

            var SelectedCourseId = HttpContext.Session.GetString("SelectedCourseId");
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/LessonsVideo", lesson.videoFile.FileName);

            FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);

            lesson.videoFile.CopyTo(stream);

            lesson.VideoPath = @"/LessonsVideo/" + lesson.videoFile.FileName;
            lesson.CourseId = SelectedCourseId;
            lesson.Id = id;
            ModelState.Remove("CourseId");
            ModelState.Remove("Id");

            if (ModelState.IsValid)
            { 

                _context.lessons.Add(lesson);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId", lesson.CourseId);
            //ViewData["Id"] = new SelectList(_context.users, "Id", "Email", lesson.Id);
            return View();
        }

        // GET: LessonsV1/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lesson = await _context.lessons.FindAsync(id);
            if (lesson == null)
            {
                return NotFound();
            }
            ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId", lesson.CourseId);
            ViewData["Id"] = new SelectList(_context.users, "Id", "Email", lesson.Id);
            return View(lesson);
        }

        // POST: LessonsV1/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( [Bind("LessonId,LessonTitle,LessonDescription,videoFile,VideoPath,DocumentPath,CreatedAt")] Lesson lesson)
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
            lesson.Id = id;
            var SelectedCourseId = HttpContext.Session.GetString("SelectedCourseId");
            lesson.CourseId = SelectedCourseId;
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/LessonsVideo", lesson.videoFile.FileName);

            FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            lesson.VideoPath = @"/LessonsVideo/" + lesson.videoFile.FileName;
            ModelState.Remove("Id");
            ModelState.Remove("CourseId");
            lesson.videoFile.CopyTo(stream);
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lesson);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LessonExists(lesson.LessonId))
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
            ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId", lesson.CourseId);
            ViewData["Id"] = new SelectList(_context.users, "Id", "Email", lesson.Id);
            return View(lesson);
        }

        // GET: LessonsV1/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lesson = await _context.lessons
                .Include(l => l.course)
                .Include(l => l.user)
                .FirstOrDefaultAsync(m => m.LessonId == id);
            if (lesson == null)
            {
                return NotFound();
            }

            return View(lesson);
        }

        // POST: LessonsV1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lesson = await _context.lessons.FindAsync(id);
            if (lesson != null)
            {
                _context.lessons.Remove(lesson);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LessonExists(int id)
        {
            return _context.lessons.Any(e => e.LessonId == id);
        }

        [HttpPost]
        public IActionResult AddVideo([Bind("VideoPath,videoFile")] Lesson lesson)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/LessonsVideo", lesson.videoFile.FileName);

             FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);

             lesson.videoFile.CopyTo(stream);

           lesson.VideoPath = @"/LessonsVideo/" + lesson.videoFile.FileName;

             _context.lessons.Add(lesson);

            _context.SaveChanges();

             return RedirectToAction("Index");
           
        }
        [HttpGet]
        public IActionResult AddDocument(int CourseId)
        {
            TempData["SelectedCourseId"] = CourseId;
            TempData.Keep("SelectedCourseId");






            return View();
        }

        [HttpPost]
        public IActionResult AddDocument(int id, [Bind("LessonId,LessonTitle,LessonDescription,VideoPath,DocumentPath,documentFile,CreatedAt,CourseId,Id")] Lesson lesson)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/LessonDocument", lesson.documentFile.FileName);

            FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);

            lesson.documentFile.CopyTo(stream);

            lesson.DocumentPath = @"/LessonDocument/" + lesson.documentFile.FileName;

            var selectedCourseIdStr = TempData["SelectedCourseId"]?.ToString();
            lesson.CourseId = selectedCourseIdStr;

            _context.lessons.Update(lesson);

            _context.SaveChanges();

            return RedirectToAction("Index");
           
           
        }

        // GET: Courses/LessonDetails/{id}
        [HttpGet]
        public async Task<IActionResult> LessonDetails(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            //for unknow user 
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");

            if (loggedInUser == null)
            {



                return RedirectToAction("LessonsDetailsForUnknow", new { id = id });
            }
            //for user who loggedin but no subscription

            //selects the id of loggedinuser using the email id
            var loggedinid = _context.users.Where(u => u.Email == loggedInUser).Select(s => s.Id).FirstOrDefault();

            //get the status from subsubscription using above id
            var status = _context.subsubscriptions.Where(i => i.Id == loggedinid).Select(s => s.Status).FirstOrDefault();
            if(status==false)
            {
                return RedirectToAction("LessonsDetailsForLoggedinUser", new { id = id });
                
            }

            var lessons = await _context.lessons
                .Where(l => l.CourseId == id)
                .ToListAsync();

            var courseName = await _context.courses
                .Where(c => c.CourseId == id)
                .Select(c => c.CourseName)
                .FirstOrDefaultAsync();

            ViewBag.CourseName = courseName ?? "Course";

            
            

            return View(lessons);
        }
        public async Task <IActionResult > LessonsDetailsForUnknow( string id)
        {
            var lessons = await _context.lessons
                .Where(l => l.CourseId == id).OrderBy(l => l.LessonId).Take(1).ToListAsync();

            var courseName = await _context.courses
                   .Where(c => c.CourseId == id)
                   .Select(c => c.CourseName)
                   .FirstOrDefaultAsync();

            ViewBag.CourseName = courseName ?? "Course";


            return View((object) lessons);
        }
        public async Task<IActionResult> LessonsDetailsForLoggedinUser(string id)
        {
            var lessons = await _context.lessons
                .Where(l => l.CourseId == id).OrderBy(l => l.LessonId).Take(1).ToListAsync();

            var courseName = await _context.courses
                   .Where(c => c.CourseId == id)
                   .Select(c => c.CourseName)
                   .FirstOrDefaultAsync();

            ViewBag.CourseName = courseName ?? "Course";


            return View((object)lessons);
        }


    }
}
