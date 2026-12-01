using ClinicaVeterinaria.Domain.Entidades;
using ClinicaVeterinaria.Domain.Excecoes;
using ClinicaVeterinaria.Service.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVeterinaria.Web.Controllers;

public class TutoresController : Controller
{
    private readonly TutorService _service;

    public TutoresController(TutorService service)
    {
        _service = service;
    }

    public IActionResult Listar()
    {
        return View(_service.Listar());
    }

    public IActionResult Cadastrar()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(Tutor tutor)
    {
        if (!ModelState.IsValid)
        {
            return View(tutor);
        }

        try
        {
            tutor.Id = 0;
            _service.Cadastrar(tutor);
            return RedirectToAction(nameof(Listar));
        }
        catch (RegraDeNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(tutor);
        }
    }

    public IActionResult Editar(int id)
    {
        var tutor = _service.BuscarPorId(id);

        if (tutor == null)
        {
            return NotFound();
        }

        return View(tutor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, Tutor tutor)
    {
        if (_service.BuscarPorId(id) == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(tutor);
        }

        try
        {
            tutor.Id = id;
            _service.Atualizar(tutor);
            return RedirectToAction(nameof(Listar));
        }
        catch (RegraDeNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(tutor);
        }
    }

    public IActionResult Excluir(int id)
    {
        var tutor = _service.BuscarPorId(id);

        if (tutor == null)
        {
            return NotFound();
        }

        return View(tutor);
    }

    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public IActionResult ConfirmarExclusao(int id)
    {
        var tutor = _service.BuscarPorId(id);

        if (tutor == null)
        {
            return NotFound();
        }

        try
        {
            _service.Excluir(tutor);
            return RedirectToAction(nameof(Listar));
        }
        catch (RegraDeNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(tutor);
        }
    }
}
