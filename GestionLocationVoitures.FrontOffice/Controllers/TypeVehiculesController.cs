using Microsoft.AspNetCore.Mvc;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

public class TypeVehiculesController : Controller
{
    private readonly TypeVehiculeRepository _typeRepo = new TypeVehiculeRepository();

    // GET: /TypeVehicules
    public IActionResult Index()
    {
        var types = _typeRepo.GetAll();
        return View(types);
    }

    // GET: /TypeVehicules/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /TypeVehicules/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TypeVehicule type)
    {
        if (ModelState.IsValid)
        {
            _typeRepo.Add(type);
            return RedirectToAction("Index");
        }
        return View(type);
    }

    // GET: /TypeVehicules/Edit/5
    public IActionResult Edit(int id)
    {
        var type = _typeRepo.GetById(id);
        if (type == null)
            return NotFound();
        return View(type);
    }

    // POST: /TypeVehicules/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(TypeVehicule type)
    {
        if (ModelState.IsValid)
        {
            _typeRepo.Update(type);
            return RedirectToAction("Index");
        }
        return View(type);
    }
}
