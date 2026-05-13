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
    public class PaymentsController : Controller
    {
        private readonly MyAppDbContext _context;

        public PaymentsController(MyAppDbContext context)
        {
            _context = context;
        }

        // GET: Payments
        public async Task<IActionResult> Index()
        {
            return View(await _context.payment.ToListAsync());
        }

        // GET: Payments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.payment
                .FirstOrDefaultAsync(m => m.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // GET: Payments/Create
        public IActionResult Create()
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

            if (loggedInUser != null && loggedinuserRole == "Subscriber")
            {
                ViewBag.LoggedInUserId = loggedInUser;
                
            }
            else
            {
                return RedirectToAction("Login", "User"); // Login.cshtml + _Layout.cshtml
            }

            var Id = _context.users.Where(i => i.Email == loggedInUser).Select(s => s.Id).FirstOrDefault();
            //ViewBag.price = Price;
            ViewBag.Id = Id;
            ViewBag.price = TempData["Price"];
            return View();
        }

        // POST: Payments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PaymentId,Id,Price,DateOfPayment,PaymentMethod")] Payment payment)
        {
            payment.Status = false;

            ModelState.Remove("PaymentId");
            if (ModelState.IsValid)
            {
                _context.Add(payment);
                _context.SaveChanges();
                
            }
            TempData["PaymentId"]=payment.PaymentId;//tempdata for credit card details to make the status of payment true after the cpayment done
            TempData.Keep("PaymentId");
           
            return RedirectToAction("CardDetails");
        }

        // GET: Payments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.payment.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }
            return View(payment);
        }

        // POST: Payments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PaymentId,Id,Price,DateOfPayment,PaymentMethod,Status")] Payment payment)
        {
            if (id != payment.PaymentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(payment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaymentExists(payment.PaymentId))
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
            return View(payment);
        }

        // GET: Payments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.payment
                .FirstOrDefaultAsync(m => m.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // POST: Payments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.payment.FindAsync(id);
            if (payment != null)
            {
                _context.payment.Remove(payment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaymentExists(int id)
        {
            return _context.payment.Any(e => e.PaymentId == id);
        }

        [HttpGet]
        public IActionResult CardDetails()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CardDetails( Payment p)
        {
           
            var ids = TempData["PaymentId"]; //temp from create action to update the status
            var payment = _context.payment.Find(ids);
            if (payment != null)
            {
                payment.Status = true;

                _context.SaveChanges();
            }
            

            return RedirectToAction("Create","SubSubScriptions");
        }
        public IActionResult PaymentSuccess()
        {
            var id = TempData["PaymentID"];
            TempData["SuccessPaymentid"] = id;
            TempData.Keep("SuccessPaymentid");
            return View();
        }
        public IActionResult ViewParticularPayment()
        {
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

            if (loggedInUser != null && loggedinuserRole == "Subscriber")
            {
                ViewBag.LoggedInUserId = loggedInUser;

            }
            else
            {
                return RedirectToAction("Login", "User"); // Login.cshtml + _Layout.cshtml
            }
            
            var Id = _context.users.Where(i => i.Email == loggedInUser).Select(s => s.Id).FirstOrDefault();
            var paymentid = TempData["SuccessPaymentid"];
            var paymentdetails = _context.payment.Where(i => i.PaymentId.ToString() == paymentid).Where(i=>i.Id==Id).ToList();
            return View(paymentdetails);
        }
    }
}
