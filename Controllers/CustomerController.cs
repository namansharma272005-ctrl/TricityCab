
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
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(
            string? origin,
            string? destination)
        {
            // Get logged-in customer ID
            var customerId = _userManager.GetUserId(User);

            // Search available routes
            var query = _context.Routes
                .Where(r => r.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(origin))
            {
                query = query.Where(r =>
                    r.Origin.Contains(origin));
            }

            if (!string.IsNullOrWhiteSpace(destination))
            {
                query = query.Where(r =>
                    r.Destination.Contains(destination));
            }

            var routes = await query
                .OrderBy(r => r.Origin)
                .ToListAsync();

            // Get customer's bookings
            var customerBookings = _context.Bookings
                .Where(b => b.CustomerId == customerId);

            // Calculate booking statistics
            ViewBag.TotalBookings =
                await customerBookings.CountAsync();

            ViewBag.PendingBookings =
                await customerBookings.CountAsync(
                    b => b.Status == "Pending");

            ViewBag.ConfirmedBookings =
                await customerBookings.CountAsync(
                    b => b.Status == "Confirmed");

            ViewBag.CancelledBookings =
                await customerBookings.CountAsync(
                    b => b.Status == "Cancelled");

            // Preserve search values
            ViewBag.Origin = origin;
            ViewBag.Destination = destination;

            return View(routes);
        }
    }
}
