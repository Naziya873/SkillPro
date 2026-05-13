using Microsoft.AspNetCore.Mvc;
using MyApp.Dal;
using MyApp.Models;

namespace MyApp.Controllers
{
  

        public class SliderController : Controller

        {

            private readonly MyAppDbContext _context;

            public SliderController(MyAppDbContext context)

            {

                _context = context;

            }

            public IActionResult Index()

            {

                // getvalues from session 

                string loggedInUser = HttpContext.Session.GetString("loggedinuser");

                string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

                if (loggedInUser != null && loggedinuserRole == "Admin")

                {

                    ViewBag.LoggedInUserId = loggedInUser;

                    List<Slider> sliderList = _context.slider.ToList();

                    return View(sliderList); // returns Slider's Index.cshtml + _LayoutAdmin.cshtml

                }

                else

                {

                    return RedirectToAction("Login", "User"); // Login.cshtml + _Layout.cshtml

                }

            }

            [HttpGet]

            public IActionResult Create() // to return empty view to add new slider data including image upload

            {

                // getvalues from session 

                string loggedInUser = HttpContext.Session.GetString("loggedinuser");

                string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

                if (loggedInUser != null && loggedinuserRole == "Admin")

                {

                    ViewBag.LoggedInUserId = loggedInUser;

                    return View(); // returns Slider's Create.cshtml + _LayoutAdmin.cshtml

                }

                else

                {

                    return RedirectToAction("Login", "User"); // Login.cshtml + _Layout.cshtml

                }

            }

            [HttpPost]

            public IActionResult Create(Slider s)

            {

                // write validation logic here      

                // saving file at server side file system

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images", s.SliderImage.FileName);

                FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);

                s.SliderImage.CopyTo(stream);

                // slider information with file information in database

                s.SliderImagePath = @"/Images/" + s.SliderImage.FileName;

                if (ModelState.IsValid)

                {

                    _context.slider.Add(s);

                    _context.SaveChanges();

                    return RedirectToAction("Index");

                }

                else

                {

                    return View(s);

                }

            }

            [HttpGet]

            public IActionResult Edit(int Id)

            {

                // getvalues from session 

                string loggedInUser = HttpContext.Session.GetString("loggedinuser");

                string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

                if (loggedInUser != null && loggedinuserRole == "Admin")

                {

                    Slider s = _context.slider.Find(Id);

                    return View(s); // returns Slider's Edit.cshtml + _LayoutAdmin.cshtml

                }

                else

                {

                    return RedirectToAction("Login", "User"); // Login.cshtml + _Layout.cshtml

                }

            }

            [HttpPost]

            public IActionResult Edit(Slider upS)

            {

                Slider eS = _context.slider.Find(upS.SliderId);

                var filePath = "";

                // write server side validation logic here if required     

                // saving file at server side file system

                // if new slider image is available 

                if (upS.SliderImage != null)

                {

                    filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images", upS.SliderImage.FileName);

                    FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);

                    upS.SliderImage.CopyTo(stream);

                    // replace old path with new path

                    eS.SliderImagePath = @"/Images/" + upS.SliderImage.FileName;

                }

               

                eS.DisplayOrderNo = upS.DisplayOrderNo;

                if (ModelState.IsValid)

                {

                    // update database

                    _context.SaveChanges();

                    return RedirectToAction("Index");

                }

                else

                {

                    return View(upS);

                }

            }

            [HttpGet]

            public IActionResult Details(int Id)

            {

                // getvalues from session 

                string loggedInUser = HttpContext.Session.GetString("loggedinuser");

                string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

                if (loggedInUser != null && loggedinuserRole == "Admin")

                {

                    Slider s = _context.slider.Find(Id);

                    return View(s); // returns Slider's Details.cshtml + _LayoutAdmin.cshtml

                }

                else

                {

                    return RedirectToAction("Login", "User"); // Login.cshtml + _Layout.cshtml

                }

            }

            public IActionResult Delete(int Id)

            {

                Slider s = _context.slider.Find(Id);

                _context.slider.Remove(s);

                _context.SaveChanges();

                return RedirectToAction("Index");

            }

        }

 }




