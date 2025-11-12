using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TourManagementSystem.Data;
using TourManagementSystem.Models;
using System.Linq;

namespace TourManagementSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all bookings
        public IActionResult Index()
        {
            var bookings = _context.Bookings
                .Select(b => new
                {
                    b.Id,
                    CustomerName = b.Customer.Name,
                    TourName = b.TourPackage.Name,
                    b.BookingDate
                }).ToList();

            return View(bookings);
        }

        // Show form to create booking
        public IActionResult Create()
        {
            ViewBag.Customers = new SelectList(_context.Customers, "Id", "Name");
            ViewBag.Tours = new SelectList(_context.TourPackages, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                _context.Bookings.Add(booking);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Customers = new SelectList(_context.Customers, "Id", "Name");
            ViewBag.Tours = new SelectList(_context.TourPackages, "Id", "Name");
            return View(booking);
        }
    }
}

