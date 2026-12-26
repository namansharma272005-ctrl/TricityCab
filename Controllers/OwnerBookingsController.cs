
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TricityCab.Data;
using TricityCab.Security;

namespace TricityCab.Controllers
{
    [Authorize(Roles = AppRoles.Owner)]
    public class OwnerBookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OwnerBookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display bookings with search and status filter
        public async Task<IActionResult> Index(
            string? searchString,
            string? statusFilter)
        {
            var query = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Route)
                .AsQueryable();

            // Search by customer name, email or booking ID
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(b =>
                    b.Customer!.FullName!.Contains(searchString) ||
                    b.Customer.Email!.Contains(searchString) ||
                    b.Id.ToString() == searchString);
            }

            // Filter by booking status
            if (!string.IsNullOrWhiteSpace(statusFilter) &&
                statusFilter != "All")
            {
                query = query.Where(b =>
                    b.Status == statusFilter);
            }

            var bookings = await query
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.StatusFilter = statusFilter ?? "All";

            return View(bookings);
        }

        // Confirm a booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            if (booking.Status == "Pending")
            {
                booking.Status = "Confirmed";
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Cancel a booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            if (booking.Status == "Pending")
            {
                booking.Status = "Cancelled";
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
