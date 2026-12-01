using ClinicaVeterinaria.Domain.Excecoes;
using ClinicaVeterinaria.Service.Servicos;
using ClinicaVeterinaria.Web.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVeterinaria.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class AnimaisController : ControllerBase
{
    private readonly AnimalService _service;

    public AnimaisController(AnimalService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ObterTodos()
    {
        var animais = _service.Listar().Select(AnimalDto.DeAnimal);
        return Ok(animais);
    }

    [HttpGet("{id}")]
    public IActionResult ObterPorId(int id)
    {
        var animal = _service.BuscarPorId(id);

        if (animal == null)
        {
            return NotFound(new { mensagem = "Animal não encontrado." });
        }

        return Ok(AnimalDto.DeAnimal(animal));
    }

    [HttpPost]
    public IActionResult Criar(AnimalDto dto)
    {
        try
        {
            var animal = dto.ParaAnimal();
            _service.Cadastrar(animal);

            var criado = _service.BuscarPorId(animal.Id)!;
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, AnimalDto.DeAnimal(criado));
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, AnimalDto dto)
    {
        if (_service.BuscarPorId(id) == null)
        {
            return NotFound(new { mensagem = "Animal não encontrado." });
        }

        try
        {
            var animal = dto.ParaAnimal();
            animal.Id = id;
            _service.Atualizar(animal);

            return Ok(AnimalDto.DeAnimal(_service.BuscarPorId(id)!));
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Remover(int id)
    {
        var animal = _service.BuscarPorId(id);

        if (animal == null)
        {
            return NotFound(new { mensagem = "Animal não encontrado." });
        }

        _service.Excluir(animal);
        return Ok(new { mensagem = "Animal excluído com sucesso." });
    }
}
