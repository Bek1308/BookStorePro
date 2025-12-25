using BookstorePro.Data;
using BookstorePro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookstorePro.Controllers
{
    public class SalesController : Controller
    {
        private readonly BookstoreDbContext _context;

        public SalesController(BookstoreDbContext context)
        {
            _context = context;
        }

        // GET: Sales
        public async Task<IActionResult> Index()
        {
            var sales = await _context.Sales
                .Include(s => s.Book)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            return View(sales);
        }

        // GET: Sales/Cancel/5
        public async Task<IActionResult> Cancel(int? id)
        {
            if (id == null) return NotFound();

            var sale = await _context.Sales
                .Include(s => s.Book)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sale == null) return NotFound();

            if (sale.IsCancelled)
            {
                return BadRequest("This sale is already cancelled.");
            }

            return View(sale);
        }

        // POST: Sales/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, string cancelReason)
        {
            var sale = await _context.Sales
                .Include(s => s.Book)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null) return NotFound();

            if (sale.IsCancelled) return BadRequest("Already cancelled.");

            sale.IsCancelled = true;
            sale.CancelledAt = DateTime.UtcNow;
            sale.CancelReason = cancelReason;

            // Return stock
            sale.Book.StockQuantity += sale.Quantity;
            sale.Book.UpdatedAt = DateTime.UtcNow;

            _context.Update(sale);
            _context.Update(sale.Book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}