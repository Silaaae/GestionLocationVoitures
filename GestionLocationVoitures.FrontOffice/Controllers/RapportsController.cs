using Microsoft.AspNetCore.Mvc;
using GestionLocationVoitures.DAL.Repositories;

namespace GestionLocationVoitures.Web.Controllers
{
    public class RapportsController : Controller
    {
        private readonly LocationRepository _locationRepo;
        private readonly PaiementRepository _paiementRepo;
        private readonly VehiculeRepository _vehiculeRepo;

        public RapportsController(LocationRepository locationRepo,
                                  PaiementRepository paiementRepo,
                                  VehiculeRepository vehiculeRepo)
        {
            _locationRepo = locationRepo;
            _paiementRepo = paiementRepo;
            _vehiculeRepo = vehiculeRepo;
        }

        public IActionResult Index() => View();

        public IActionResult Locations()
        {
            var locations = _locationRepo.GetAll();
            return View(locations);
        }

        public IActionResult Revenus()
        {
            var paiements = _paiementRepo.GetAll();
            var total = paiements.Sum(p => p.Montant);
            ViewBag.Total = total;
            return View(paiements);
        }

        public IActionResult Vehicules()
        {
            var vehicules = _vehiculeRepo.GetAll();
            return View(vehicules);
        }
    }
}
