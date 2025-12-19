using Microsoft.AspNetCore.Mvc;
using GestionLocationVoitures.DAL.Repositories;

namespace GestionLocationVoitures.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ClientRepository _clientRepo;
        private readonly VehiculeRepository _vehiculeRepo;
        private readonly LocationRepository _locationRepo;
        private readonly PaiementRepository _paiementRepo;

        public DashboardController(
            ClientRepository clientRepo,
            VehiculeRepository vehiculeRepo,
            LocationRepository locationRepo,
            PaiementRepository paiementRepo)
        {
            _clientRepo = clientRepo;
            _vehiculeRepo = vehiculeRepo;
            _locationRepo = locationRepo;
            _paiementRepo = paiementRepo;
        }

        public IActionResult Index()
        {
            ViewBag.NbClients = _clientRepo.GetAll().Count;
            ViewBag.NbVehicules = _vehiculeRepo.GetAll().Count;
            ViewBag.NbLocations = _locationRepo.GetAll().Count;
            ViewBag.Revenus = _paiementRepo.GetAll().Sum(p => p.Montant);
            ViewBag.User = HttpContext.Session.GetString("User") ?? "Invité";

            return View();
        }
    }
}
