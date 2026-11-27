using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagement.Payment;

namespace HotelManagement.Controllers
{
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly PaymentsDbContext _context;

        public PaymentsController(PaymentsDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Payment.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var payments = await _context.Payment.FirstOrDefaultAsync(m => m.Id == id);
            if (payments == null) return NotFound();

            return View(payments);
        }

        public async Task<IActionResult> Receipt(int? id)
        {
            if (id == null) return NotFound();

            var payment = await _context.Payment.FirstOrDefaultAsync(m => m.Id == id);
            if (payment == null) return NotFound();

            return View(payment);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,GuestName,PaymentMethod,Amount")] Payments payments)
        {
            if (ModelState.IsValid)
            {
                _context.Add(payments);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(payments);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var payments = await _context.Payment.FindAsync(id);
            if (payments == null) return NotFound();

            return View(payments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,GuestName,PaymentMethod,Amount")] Payments payments)
        {
            if (id != payments.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(payments);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaymentsExists(payments.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(payments);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var payments = await _context.Payment.FirstOrDefaultAsync(m => m.Id == id);
            if (payments == null) return NotFound();

            return View(payments);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payments = await _context.Payment.FindAsync(id);
            if (payments != null)
            {
                _context.Payment.Remove(payments);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaymentsExists(int id)
        {
            return _context.Payment.Any(e => e.Id == id);
        }
    }
}