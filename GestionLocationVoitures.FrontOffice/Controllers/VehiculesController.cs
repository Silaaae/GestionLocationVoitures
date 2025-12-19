using Microsoft.AspNetCore.Mvc;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.FrontOffice.Controllers
{
    public class VehiculesController : Controller
    {
        private readonly VehiculeRepository _vehiculeRepo = new VehiculeRepository();
        private readonly TypeVehiculeRepository _typeRepo = new TypeVehiculeRepository();
        public IActionResult Index() => View(_vehiculeRepo.GetAll());

        public IActionResult Details(int IdVehicule)
        {
            var vehicule = _vehiculeRepo.GetById(IdVehicule);
            if (vehicule == null) return NotFound();
            return View(vehicule);
        }
        // GET: Vehicules/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Vehicules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Vehicule vehicule)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TypesVehicules = _typeRepo.GetAll(); // IMPORTANT
                return View(vehicule);
            }

            _vehiculeRepo.Add(vehicule);
            return RedirectToAction(nameof(Index));
        }


    }
}
