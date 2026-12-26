
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TricityCab.Data;
using TricityCab.Models;
using TricityCab.Security;

namespace TricityCab.Controllers
{
    [Authorize(Roles = AppRoles.Owner)]
    public class RoutesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoutesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all routes
        public async Task<IActionResult> Index()
        {
            var routes = await _context.Routes
                .OrderBy(r => r.Origin)
                .ToListAsync();

            return View(routes);
        }

        // Display Create page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save new route
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TricityCab.Models.Route route)
        {
            if (!ModelState.IsValid)
                return View(route);

            route.CreatedAt = DateTime.Now;

            _context.Routes.Add(route);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display Edit page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var route = await _context.Routes.FindAsync(id);

            if (route == null)
                return NotFound();

            return View(route);
        }

        // Update route
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, TricityCab.Models.Route route)
        {
            if (id != route.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(route);

            var existingRoute = await _context.Routes.FindAsync(id);

            if (existingRoute == null)
                return NotFound();

            existingRoute.Origin = route.Origin;
            existingRoute.Destination = route.Destination;
            existingRoute.OneWayFare = route.OneWayFare;
            existingRoute.IsActive = route.IsActive;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display Delete confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var route = await _context.Routes.FindAsync(id);

            if (route == null)
                return NotFound();

            return View(route);
        }

        // Delete route from database
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var route = await _context.Routes.FindAsync(id);

            if (route == null)
                return NotFound();

            _context.Routes.Remove(route);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
