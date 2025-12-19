using GestionLocationVoitures.DAL.Models;
using GestionLocationVoitures.DAL.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GestionLocationVoitures.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ClientRepository _clientRepo;
        private readonly VehiculeRepository _vehiculeRepo;
        private readonly LocationRepository _locationRepo;
        private readonly PaiementRepository _paiementRepo;
        private readonly TypeVehiculeRepository _typevehiculeRepo;

        public DashboardController(
            ClientRepository clientRepo,
            VehiculeRepository vehiculeRepo,
            LocationRepository locationRepo,
            TypeVehiculeRepository typevehiculeRepo,
            PaiementRepository paiementRepo)
        {
            _clientRepo = clientRepo;
            _vehiculeRepo = vehiculeRepo;
            _locationRepo = locationRepo;
            _typevehiculeRepo = typevehiculeRepo;
            _paiementRepo = paiementRepo;
        }

        public IActionResult Index()
        {
            var clients = _clientRepo.GetAll() ?? new List<Client>();
            var vehicules = _vehiculeRepo.GetAll() ?? new List<Vehicule>();
            var locations = _locationRepo.GetAll() ?? new List<Location>();
            var typeVehicules = _typevehiculeRepo.GetAll() ?? new List<TypeVehicule>();
            var paiements = _paiementRepo.GetAll() ?? new List<Paiement>();


            ViewBag.NbClients = clients.Count;
            ViewBag.NbVehicules = vehicules.Count;
            ViewBag.NbLocations = locations.Count;
            ViewBag.NbTypeVehicules = typeVehicules.Count;
            ViewBag.Revenus = paiements.Sum(p => p.Montant);
            ViewBag.User = HttpContext.Session.GetString("User") ?? "Invité";

            return View();
        }
    }
}
