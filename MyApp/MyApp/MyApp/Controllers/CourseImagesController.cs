using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Humanizer.Localisation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyApp.Dal;
using MyApp.Models;

namespace MyApp.Controllers
{
    public class CourseImagesController : Controller
    {
        private readonly MyAppDbContext _context;

        public CourseImagesController(MyAppDbContext context)
        {
            _context = context;
        }

        // GET: CourseImages
        public async Task<IActionResult> Index()
        {
           // var myAppDbContext = _context.CourseImage.Include(c => c.course);
           // return View(await myAppDbContext.ToListAsync());


            List<CourseImage> imglist = _context.CourseImage.Include("course").ToList();

            return View(imglist);
        }

        // GET: CourseImages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var courseImage = await _context.CourseImage
                .Include(c => c.course)
                .FirstOrDefaultAsync(m => m.CourseImageId == id);
            if (courseImage == null)
            {
                return NotFound();
            }

            return View(courseImage);
        }

        // GET: CourseImages/Create
        [HttpGet]
        public IActionResult Create()
        {
            List<SelectListItem> imagelist = new List<SelectListItem>();

            foreach (Course c in _context.courses)
            {
                imagelist.Add(new SelectListItem(c.CourseName, c.CourseId.ToString()));
            }
            ViewBag.CourseId = imagelist;

           // ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId");
            return View();
        }

        // POST: CourseImages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        /* public async Task<IActionResult> Create([Bind("CourseImageId,CourseImagePath,CourseId")] CourseImage courseImage)
         {
             /* if (ModelState.IsValid)
              {
                  _context.Add(courseImage);
                  await _context.SaveChangesAsync();
                  return RedirectToAction(nameof(Index));
              }
              ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId", courseImage.CourseId);
              return View(courseImage);

         }*/
        [HttpPost]
        public IActionResult Create(CourseImage ci)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot/CourseImages", ci.courselogo.FileName);
            FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            ci.courselogo.CopyTo(stream);
            ci.CourseImagePath = @"/CourseImages/" + ci.courselogo.FileName;
            _context.CourseImage.Add(ci);
           _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: CourseImages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var courseImage = await _context.CourseImage.FindAsync(id);
            if (courseImage == null)
            {
                return NotFound();
            }
            ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId", courseImage.CourseId);
            return View(courseImage);
        }

        // POST: CourseImages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CourseImageId,courselogo,CourseId")] CourseImage courseImage)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/CourseImages", courseImage.courselogo.FileName);
            FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            courseImage.courselogo.CopyTo(stream);
            courseImage.CourseImagePath = @"/CourseImages/" + courseImage.courselogo.FileName;
            
            
            if (id != courseImage.CourseImageId)
            {
                return NotFound();
            }
            ModelState.Remove("CourseImagePath");
            
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(courseImage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseImageExists(courseImage.CourseImageId))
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
            ViewData["CourseId"] = new SelectList(_context.courses, "CourseId", "CourseId", courseImage.CourseId);
            return View(courseImage);
        }

        // GET: CourseImages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var courseImage = await _context.CourseImage
                .Include(c => c.course)
                .FirstOrDefaultAsync(m => m.CourseImageId == id);
            if (courseImage == null)
            {
                return NotFound();
            }

            return View(courseImage);
        }

        // POST: CourseImages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var courseImage = await _context.CourseImage.FindAsync(id);
            if (courseImage != null)
            {
                _context.CourseImage.Remove(courseImage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CourseImageExists(int id)
        {
            return _context.CourseImage.Any(e => e.CourseImageId == id);
        }
    }
}
