using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CrashMapMvc.Models;

namespace CrashMapApi_Project.Controllers
{
    public class CollisionsController : Controller
    {
        private readonly CrashDbContext _context;

        public CollisionsController(CrashDbContext context)
        {
            _context = context;
        }
        // GET: Collisions
        public async Task<IActionResult> Index()
        {
            return View(await _context.Collisions.ToListAsync());
        }

        // GET: Collisions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var collision = await _context.Collisions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (collision == null)
            {
                return NotFound();
            }

            return View(collision);
        }

        // GET: Collisions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Collisions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Latitude,Longitude,Location,Municipality,CrashType,Month,Year,CrashCount,Geom")] Collision collision)
        {
            if (ModelState.IsValid)
            {
                _context.Add(collision);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(collision);
        }

        // GET: Collisions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var collision = await _context.Collisions.FindAsync(id);
            if (collision == null)
            {
                return NotFound();
            }
            return View(collision);
        }

        // POST: Collisions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Latitude,Longitude,Location,Municipality,CrashType,Month,Year,CrashCount,Geom")] Collision collision)
        {
            if (id != collision.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(collision);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CollisionExists(collision.Id))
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
            return View(collision);
        }

        // GET: Collisions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var collision = await _context.Collisions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (collision == null)
            {
                return NotFound();
            }

            return View(collision);
        }

        // POST: Collisions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var collision = await _context.Collisions.FindAsync(id);
            if (collision != null)
            {
                _context.Collisions.Remove(collision);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CollisionExists(int id)
        {
            return _context.Collisions.Any(e => e.Id == id);
        }

        [HttpGet]
        public async Task<IActionResult> GetCrashes(string year = "all")
        {
            var query = _context.Collisions.AsQueryable();

            if (year != "all" && int.TryParse(year, out int y))
            {
                query = query.Where(c => c.Year == y);
            }
            else
            {
                int fromYear = DateTime.Now.Year - 3;
                query = query.Where(c => c.Year >= fromYear);
            }

            var features = await query
                .Select(c => new
                {
                    type = "Feature",
                    geometry = new
                    {
                        type = "Point",
                        coordinates = new[] { c.Longitude, c.Latitude }
                    },
                    properties = new
                    {
                        id = c.Id,
                        date = $"{c.Month} {c.Year}",
                        type = c.CrashType,
                        count = c.CrashCount,
                        location = c.Location
                    }
                })
                .ToListAsync();

            return Json(new
            {
                type = "FeatureCollection",
                features
            });
        }

        [HttpGet]
        public async Task<IActionResult> Area(string year = "all", string? bbox = null)
        {
            double minLon = 0, minLat = 0, maxLon = 0, maxLat = 0;
            if (!string.IsNullOrEmpty(bbox))
            {
                var parts = bbox.Split(',');
                minLon = double.Parse(parts[0]);
                minLat = double.Parse(parts[1]);
                maxLon = double.Parse(parts[2]);
                maxLat = double.Parse(parts[3]);
            }

            var query = _context.Collisions.AsQueryable();

            if (year != "all" && int.TryParse(year, out int y))
                query = query.Where(c => c.Year == y);
            else
            {
                int fy = DateTime.Now.Year - 3;
                query = query.Where(c => c.Year >= fy);
            }

            query = query.Where(c =>
                c.Longitude >= minLon && c.Longitude <= maxLon &&
                c.Latitude >= minLat && c.Latitude <= maxLat
            );

            var list = await query
                .OrderByDescending(c => c.CrashCount)
                .Take(50)
                .ToListAsync();

            ViewData["Year"] = year;
            ViewData["BBox"] = bbox;
            return View(list);
        }

        public async Task<IActionResult> Map(string year = "all", string month = "all", string type = "all", string location = "")
        {
            var query = _context.Collisions
                .Where(c => c.Latitude != null && c.Longitude != null)
                .AsQueryable();

            if (year != "all" && int.TryParse(year, out int yearVal))
                query = query.Where(c => c.Year == yearVal);

            if (month != "all")
                query = query.Where(c => c.Month == month);

            if (type != "all")
                query = query.Where(c => c.CrashType == type);

            if (!string.IsNullOrWhiteSpace(location))
                query = query.Where(c => c.Location.Contains(location));

            var result = await query
                .GroupBy(c => new { c.Latitude, c.Longitude, c.Location, c.CrashType, c.Year })
                .Select(g => new
                {
                    latitude = g.Key.Latitude,
                    longitude = g.Key.Longitude,
                    location = g.Key.Location,
                    crashType = g.Key.CrashType,
                    year = g.Key.Year,
                    count = g.Count()
                })

                .ToListAsync();

            var locations = await _context.Collisions
                .Where(c => !string.IsNullOrEmpty(c.Location))
                .Select(c => c.Location)
                .Distinct()
                .OrderBy(loc => loc)
                .ToListAsync();

            // Send filter selections back to view
            ViewBag.Locations = locations;
            ViewBag.SelectedYear = year;
            ViewBag.SelectedMonth = month;
            ViewBag.SelectedType = type;
            ViewBag.SelectedLocation = location;

            return View(result);
        }


    }
}
