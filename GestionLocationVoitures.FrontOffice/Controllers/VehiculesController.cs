using Microsoft.AspNetCore.Mvc;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.Controllers
{
    public class VehiculesController : Controller
    {
        private readonly VehiculeRepository _repo = new VehiculeRepository();

        // GET: /Vehicules
        public IActionResult Index()
        {
            var list = _repo.GetAll();
            return View(list);
        }

        // GET: /Vehicules/Details/5
        public IActionResult Details(int id)
        {
            var vehicule = _repo.GetById(id);
            if (vehicule == null) return NotFound();
            return View(vehicule);
        }

        // GET: /Vehicules/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Vehicules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Vehicule v)
        {
            if (ModelState.IsValid)
            {
                _repo.Add(v);
                return RedirectToAction("Index");
            }
            return View(v);
        }

        // GET: /Vehicules/Edit/5
        public IActionResult Edit(int id)
        {
            var v = _repo.GetById(id);
            if (v == null) return NotFound();
            return View(v);
        }

        // POST: /Vehicules/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Vehicule v)
        {
            if (ModelState.IsValid)
            {
                _repo.Update(v);
                return RedirectToAction("Index");
            }
            return View(v);
        }

        // GET: /Vehicules/Delete/5
        public IActionResult Delete(int id)
        {
            var v = _repo.GetById(id);
            if (v == null) return NotFound();
            return View(v);
        }

        // POST: /Vehicules/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
