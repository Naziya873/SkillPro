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
    public class SubSubScriptionsController : Controller
    {
        private readonly MyAppDbContext _context;

        public SubSubScriptionsController(MyAppDbContext context)
        {
            _context = context;
        }

        // GET: SubSubScriptions
        public async Task<IActionResult> Index()
        {
            var myAppDbContext = _context.subsubscriptions.Include(s => s.payments).Include(s => s.subscription).Include(s => s.user);
            return View(await myAppDbContext.ToListAsync());
        }

        // GET: SubSubScriptions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subSubScription = await _context.subsubscriptions
                .Include(s => s.payments)
                .Include(s => s.subscription)
                .Include(s => s.user)
                .FirstOrDefaultAsync(m => m.SubSubScriptionId == id);
            if (subSubScription == null)
            {
                return NotFound();
            }

            return View(subSubScription);
        }

        // GET: SubSubScriptions/Create
        public IActionResult Create()
        {
            //get loggeding user id
            string loggedInUser = HttpContext.Session.GetString("loggedinuser");
            string loggedinuserRole = HttpContext.Session.GetString("loggedinuserRole");

            if (loggedInUser != null && loggedinuserRole == "Subscriber")
            {
                ViewBag.LoggedInUserId = loggedInUser;
                // returns Index.cshtml + _LayoutAdmin.cshtml
            }
            else
            {
                return RedirectToAction("Login", "User"); // Login.cshtml + _Layout.cshtml
            }
            // //selects the id of loggedinuser using the email id
            ViewBag.Id = _context.users.Where(u => u.Email == loggedInUser).Select(s => s.Id).FirstOrDefault();
            //get subscription id temp from  subscribernow from subcription
            var SubscriptionId = TempData["subscriptionid"];
            ViewBag.SubscriptionId= SubscriptionId;
           //get payment id
           var PaymentId = TempData["PaymentId"];
            ViewBag.PaymentId = PaymentId;

            //get the date of payment from the payment table and assign to date od subscription

            var dateofpayment = _context.payment.Where(p => p.PaymentId.ToString() == PaymentId).Select(p => p.DateOfPayment).FirstOrDefault();
            ViewBag.DateofPayment = dateofpayment;


            //set the expire date by adding  the duration fo days from the subscription to dateofpayment 

            var  durationofdays =_context.subscription.Where(p => p.SubscriptionId.ToString()==SubscriptionId).Select(p => p.DurationInDays).FirstOrDefault();

            DateTime enddate=dateofpayment.AddDays(durationofdays);
            ViewBag.EndDate = enddate;
            //status should be true if the payment status is ture
            var paymentstatus=_context.payment.Where(p => p.Status==true).Select(p => p.Status).FirstOrDefault();
            if(paymentstatus==true)
            {
                ViewBag.PaymentStatus = paymentstatus;
            }



            //ViewData["PaymentId"] = new SelectList(_context.payment, "PaymentId", "PaymentMethod");
            //ViewData["SubscriptionId"] = new SelectList(_context.subscription, "SubscriptionId", "Description");
            //ViewData["Id"] = new SelectList(_context.users, "Id", "Email");
            return View();
        }

        // POST: SubSubScriptions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SubSubScriptionId,Id,SubscriptionId,PaymentId,DateOfSubscription,ExpiryDate,Status")] SubSubScription subSubScription)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subSubScription);
                await _context.SaveChangesAsync();
                
            }
            TempData["PaymentID"] = subSubScription.PaymentId;
            TempData.Keep("PaymentID");
            return RedirectToAction("PaymentSuccess","Payments");
        }

        // GET: SubSubScriptions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subSubScription = await _context.subsubscriptions.FindAsync(id);
            if (subSubScription == null)
            {
                return NotFound();
            }
            ViewData["PaymentId"] = new SelectList(_context.payment, "PaymentId", "PaymentMethod", subSubScription.PaymentId);
            ViewData["SubscriptionId"] = new SelectList(_context.subscription, "SubscriptionId", "Description", subSubScription.SubscriptionId);
            ViewData["Id"] = new SelectList(_context.users, "Id", "Email", subSubScription.Id);
            return View(subSubScription);
        }

        // POST: SubSubScriptions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SubSubScriptionId,Id,SubscriptionId,PaymentId,DateOfSubscription,ExpiryDate,Status")] SubSubScription subSubScription)
        {
            if (id != subSubScription.SubSubScriptionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subSubScription);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubSubScriptionExists(subSubScription.SubSubScriptionId))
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
            ViewData["PaymentId"] = new SelectList(_context.payment, "PaymentId", "PaymentMethod", subSubScription.PaymentId);
            ViewData["SubscriptionId"] = new SelectList(_context.subscription, "SubscriptionId", "Description", subSubScription.SubscriptionId);
            ViewData["Id"] = new SelectList(_context.users, "Id", "Email", subSubScription.Id);
            return View(subSubScription);
        }

        // GET: SubSubScriptions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subSubScription = await _context.subsubscriptions
                .Include(s => s.payments)
                .Include(s => s.subscription)
                .Include(s => s.user)
                .FirstOrDefaultAsync(m => m.SubSubScriptionId == id);
            if (subSubScription == null)
            {
                return NotFound();
            }

            return View(subSubScription);
        }

        // POST: SubSubScriptions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subSubScription = await _context.subsubscriptions.FindAsync(id);
            if (subSubScription != null)
            {
                _context.subsubscriptions.Remove(subSubScription);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SubSubScriptionExists(int id)
        {
            return _context.subsubscriptions.Any(e => e.SubSubScriptionId == id);
        }
    }
}
