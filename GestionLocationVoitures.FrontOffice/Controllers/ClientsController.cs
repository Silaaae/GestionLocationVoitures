using Microsoft.AspNetCore.Mvc;
using GestionLocationVoitures.DAL.Models;
using GestionLocationVoitures.DAL.Repositories;

public class ClientsController : Controller
{
    private readonly ClientRepository _clientRepo = new ClientRepository();

    public IActionResult Index() => View(_clientRepo.GetAll());

    public IActionResult Details(int IdClient)
    {
        var client = _clientRepo.GetById(IdClient);
        if (client == null) return NotFound();
        return View(client);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Client client)
    {
        if (!ModelState.IsValid) return View(client);

        // valeurs par défaut si nécessaire
        if (string.IsNullOrEmpty(client.MotDePasse))
            client.MotDePasse = "1234";
        if (string.IsNullOrEmpty(client.NumeroPermis))
            client.NumeroPermis = "0000";
        if (client.DateNaissance == DateTime.MinValue)
            client.DateNaissance = DateTime.Now.AddYears(-18);

        client.DateInscription = DateTime.Now;
        client.Actif = true;

        _clientRepo.Add(client);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int IdClient)
    {
        var client = _clientRepo.GetById(IdClient);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpPost]
    public IActionResult Edit(Client client)
    {
        if (!ModelState.IsValid) return View(client);

        _clientRepo.Update(client);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int IdClient)
    {
        bool success = _clientRepo.Delete(IdClient);
        if (!success)
            return BadRequest("Impossible de supprimer le client.");

        return RedirectToAction(nameof(Index));
    }

}
