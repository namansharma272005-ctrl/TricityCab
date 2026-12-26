
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TricityCab.Data;
using TricityCab.Models;
using TricityCab.Security;

namespace TricityCab.Controllers
{
    [Authorize(Roles = AppRoles.Customer)]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int routeId)
        {
            var route = await _context.Routes
                .FirstOrDefaultAsync(r => r.Id == routeId && r.IsActive);

            if (route == null)
                return NotFound();

            ViewBag.Route = route;

            return View(new Booking
            {
                RouteId = route.Id,
                TravelDate = DateTime.Today.AddDays(1)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            ModelState.Remove(nameof(Booking.CustomerId));
            ModelState.Remove(nameof(Booking.Customer));
            ModelState.Remove(nameof(Booking.Route));
            ModelState.Remove(nameof(Booking.TotalFare));
            ModelState.Remove(nameof(Booking.Status));
            ModelState.Remove(nameof(Booking.BookingDate));

            var route = await _context.Routes
                .FirstOrDefaultAsync(r =>
                    r.Id == booking.RouteId && r.IsActive);

            if (route == null)
                return NotFound();

            if (booking.TravelDate.Date <= DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(booking.TravelDate),
                    "Please select a future travel date.");
            }

            if (booking.TravelTime < TimeSpan.Zero ||
                booking.TravelTime >= TimeSpan.FromDays(1))
            {
                ModelState.AddModelError(
                    nameof(booking.TravelTime),
                    "Please enter a valid travel time.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Route = route;
                return View(booking);
            }

            booking.CustomerId = _userManager.GetUserId(User)!;
            booking.TotalFare = route.OneWayFare;
            booking.Status = "Pending";
            booking.BookingDate = DateTime.Now;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Your cab booking has been submitted successfully!";

            return RedirectToAction(nameof(MyBookings));
        }

        // Customer booking history
        public async Task<IActionResult> MyBookings()
        {
            var customerId = _userManager.GetUserId(User);

            var bookings = await _context.Bookings
                .Include(b => b.Route)
                .Where(b => b.CustomerId == customerId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }

        // View individual booking details
        public async Task<IActionResult> Details(int id)
        {
            var customerId = _userManager.GetUserId(User);

            var booking = await _context.Bookings
                .Include(b => b.Route)
                .FirstOrDefaultAsync(b =>
                    b.Id == id &&
                    b.CustomerId == customerId);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        // Cancel customer's own pending booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var customerId = _userManager.GetUserId(User);

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b =>
                    b.Id == id &&
                    b.CustomerId == customerId);

            if (booking == null)
                return NotFound();

            if (booking.Status == "Pending")
            {
                booking.Status = "Cancelled";
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Your booking has been cancelled successfully.";
            }

            return RedirectToAction(nameof(MyBookings));
        }
    }
}
