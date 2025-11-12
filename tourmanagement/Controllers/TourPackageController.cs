using Microsoft.AspNetCore.Mvc;
using TourManagementSystem.Data;
using TourManagementSystem.Models;
using System.Linq;

namespace TourManagementSystem.Controllers
{
    public class TourPackageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TourPackageController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: TourPackage
        public IActionResult Index()
        {
            var packages = _context.TourPackages.ToList();
            return View(packages);
        }

        // GET: TourPackage/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TourPackage/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TourPackage tourPackage)
        {
            if (ModelState.IsValid)
            {
                _context.TourPackages.Add(tourPackage);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(tourPackage);
        }

        // GET: TourPackage/Edit/5
        public IActionResult Edit(int id)
        {
            var package = _context.TourPackages.Find(id);
            if (package == null)
            {
                return NotFound();
            }
            return View(package);
        }

        // POST: TourPackage/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TourPackage tourPackage)
        {
            if (ModelState.IsValid)
            {
                _context.TourPackages.Update(tourPackage);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(tourPackage);
        }

        // GET: TourPackage/Delete/5
        public IActionResult Delete(int id)
        {
            var package = _context.TourPackages.Find(id);
            if (package == null)
            {
                return NotFound();
            }
            return View(package);
        }

        // POST: TourPackage/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var package = _context.TourPackages.Find(id);
            if (package != null)
            {
                _context.TourPackages.Remove(package);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
