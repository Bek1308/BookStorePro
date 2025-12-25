using BookstorePro.Data;
using BookstorePro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BookstorePro.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BookstoreDbContext _context;

        public HomeController(ILogger<HomeController> logger, BookstoreDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // HomeController.cs (Index action – SQLite bilan moslashtirilgan)
        [Authorize]
        public async Task<IActionResult> Index()
        {
            // Total Books
            ViewBag.TotalBooks = await _context.Books.CountAsync();

            // Total Sales (decimal Sum uchun client-side evaluation)
            var salesQuery = _context.Sales.Where(s => !s.IsCancelled);
            var salesList = await salesQuery.ToListAsync(); // Client ga o'tkazish
            ViewBag.TotalSales = salesList.Sum(s => s.TotalPrice);

            // Today's Sales Count
            ViewBag.TodaySalesCount = await _context.Sales
                .Where(s => !s.IsCancelled && s.SaleDate.Date == DateTime.UtcNow.Date)
                .CountAsync();

            // Low Stock Books
            ViewBag.LowStockBooks = await _context.Books.Where(b => b.StockQuantity < 5).CountAsync();

            // Recent Books
            ViewBag.RecentBooks = await _context.Books
                .OrderByDescending(b => b.CreatedAt)
                .Take(8)
                .ToListAsync();

            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
