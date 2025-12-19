using Microsoft.AspNetCore.Mvc;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.Controllers
{
    public class PaiementsController : Controller
    {
        private readonly PaiementRepository _paiementRepo = new PaiementRepository();

        public IActionResult Index()
        {
            return View(_paiementRepo.GetAll());
        }

        public IActionResult Details(int id)
        {
            var paiement = _paiementRepo.GetById(id);
            if (paiement == null) return NotFound();
            return View(paiement);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Paiement paiement)
        {
            if (ModelState.IsValid)
            {
                _paiementRepo.Add(paiement);
                return RedirectToAction("Index");
            }
            return View(paiement);
        }

        public IActionResult Edit(int id)
        {
            var paiement = _paiementRepo.GetById(id);
            if (paiement == null) return NotFound();
            return View(paiement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Paiement paiement)
        {
            if (ModelState.IsValid)
            {
                _paiementRepo.Update(paiement);
                return RedirectToAction("Index");
            }
            return View(paiement);
        }

        public IActionResult Delete(int id)
        {
            var paiement = _paiementRepo.GetById(id);
            if (paiement == null) return NotFound();
            return View(paiement);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _paiementRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
