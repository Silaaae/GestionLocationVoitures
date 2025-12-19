using Microsoft.AspNetCore.Mvc;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.Controllers
{
    public class LocationsController : Controller
    {
        private readonly LocationRepository _locationRepo = new LocationRepository();

        public IActionResult Index()
        {
            return View(_locationRepo.GetAll());
        }

        public IActionResult Details(int id)
        {
            var location = _locationRepo.GetById(id);
            if (location == null) return NotFound();
            return View(location);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Location location)
        {
            if (ModelState.IsValid)
            {
                _locationRepo.Add(location);
                return RedirectToAction("Index");
            }
            return View(location);
        }

        public IActionResult Edit(int id)
        {
            var location = _locationRepo.GetById(id);
            if (location == null) return NotFound();
            return View(location);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Location location)
        {
            if (ModelState.IsValid)
            {
                _locationRepo.Update(location);
                return RedirectToAction("Index");
            }
            return View(location);
        }

        public IActionResult Delete(int id)
        {
            var location = _locationRepo.GetById(id);
            if (location == null) return NotFound();
            return View(location);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _locationRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
