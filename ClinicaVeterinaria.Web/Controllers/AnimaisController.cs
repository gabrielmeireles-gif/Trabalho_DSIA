using ClinicaVeterinaria.Domain.Entidades;
using ClinicaVeterinaria.Domain.Excecoes;
using ClinicaVeterinaria.Service.Servicos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicaVeterinaria.Web.Controllers;

public class AnimaisController : Controller
{
    private readonly AnimalService _service;
    private readonly TutorService _tutorService;

    public AnimaisController(AnimalService service, TutorService tutorService)
    {
        _service = service;
        _tutorService = tutorService;
    }

    public IActionResult Listar()
    {
        return View(_service.Listar());
    }

    public IActionResult Cadastrar()
    {
        CarregarTutores();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(Animal animal)
    {
        if (!ModelState.IsValid)
        {
            CarregarTutores();
            return View(animal);
        }

        try
        {
            animal.Id = 0;
            _service.Cadastrar(animal);
            return RedirectToAction(nameof(Listar));
        }
        catch (RegraDeNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            CarregarTutores();
            return View(animal);
        }
    }

    public IActionResult Editar(int id)
    {
        var animal = _service.BuscarPorId(id);

        if (animal == null)
        {
            return NotFound();
        }

        CarregarTutores();
        return View(animal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, Animal animal)
    {
        if (_service.BuscarPorId(id) == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            CarregarTutores();
            return View(animal);
        }

        try
        {
            animal.Id = id;
            _service.Atualizar(animal);
            return RedirectToAction(nameof(Listar));
        }
        catch (RegraDeNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            CarregarTutores();
            return View(animal);
        }
    }

    public IActionResult Excluir(int id)
    {
        var animal = _service.BuscarPorId(id);

        if (animal == null)
        {
            return NotFound();
        }

        return View(animal);
    }

    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public IActionResult ConfirmarExclusao(int id)
    {
        var animal = _service.BuscarPorId(id);

        if (animal == null)
        {
            return NotFound();
        }

        _service.Excluir(animal);
        return RedirectToAction(nameof(Listar));
    }

    private void CarregarTutores()
    {
        ViewBag.Tutores = new SelectList(_tutorService.Listar(), "Id", "Nome");
    }
}
