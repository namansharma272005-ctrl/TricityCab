
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TricityCab.Data;
using TricityCab.Security;

namespace TricityCab.Controllers
{
    [Authorize(Roles = AppRoles.Owner)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Booking statistics
            ViewBag.TotalBookings =
                await _context.Bookings.CountAsync();

            ViewBag.PendingBookings =
                await _context.Bookings.CountAsync(
                    b => b.Status == "Pending");

            ViewBag.ConfirmedBookings =
                await _context.Bookings.CountAsync(
                    b => b.Status == "Confirmed");

            ViewBag.TotalRoutes =
                await _context.Routes.CountAsync(
                    r => r.IsActive);

            // Confirmed bookings
            var confirmedBookings = _context.Bookings
                .Where(b => b.Status == "Confirmed");

            // Total revenue
            ViewBag.TotalRevenue =
                await confirmedBookings
                    .SumAsync(b => (decimal?)b.TotalFare) ?? 0;

            // Current month revenue
            var today = DateTime.Today;

            var monthStart = new DateTime(
                today.Year, today.Month, 1);

            var nextMonth = monthStart.AddMonths(1);

            ViewBag.MonthlyRevenue =
                await confirmedBookings
                    .Where(b =>
                        b.BookingDate >= monthStart &&
                        b.BookingDate < nextMonth)
                    .SumAsync(b => (decimal?)b.TotalFare) ?? 0;

            // Confirmed trips
            ViewBag.TotalConfirmedTrips =
                await confirmedBookings.CountAsync();

            // Revenue report
            ViewBag.RevenueBookings =
                await confirmedBookings
                    .Include(b => b.Customer)
                    .Include(b => b.Route)
                    .OrderByDescending(b => b.BookingDate)
                    .ToListAsync();

            // Last 6 months revenue chart
            var sixMonthsAgo = new DateTime(
                today.Year, today.Month, 1).AddMonths(-5);

            var monthlyData = await confirmedBookings
                .Where(b =>
                    b.BookingDate >= sixMonthsAgo &&
                    b.BookingDate < nextMonth)
                .GroupBy(b => new
                {
                    b.BookingDate.Year,
                    b.BookingDate.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Revenue = g.Sum(b => b.TotalFare)
                })
                .ToListAsync();

            var chartLabels = new List<string>();
            var chartValues = new List<decimal>();

            for (int i = 0; i < 6; i++)
            {
                var month = sixMonthsAgo.AddMonths(i);

                chartLabels.Add(month.ToString("MMM yyyy"));

                var revenue = monthlyData
                    .FirstOrDefault(x =>
                        x.Year == month.Year &&
                        x.Month == month.Month);

                chartValues.Add(revenue?.Revenue ?? 0);
            }

            ViewBag.ChartLabels = chartLabels;
            ViewBag.ChartValues = chartValues;

            return View();
        }
    }
}
