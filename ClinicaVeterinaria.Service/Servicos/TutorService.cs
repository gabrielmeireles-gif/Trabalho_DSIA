using ClinicaVeterinaria.Domain.Entidades;
using ClinicaVeterinaria.Domain.Excecoes;
using ClinicaVeterinaria.Domain.Interfaces;

namespace ClinicaVeterinaria.Service.Servicos;

public class TutorService
{
    private readonly ITutorRepository _repository;

    public TutorService(ITutorRepository repository)
    {
        _repository = repository;
    }

    public List<Tutor> Listar()
    {
        return _repository.Listar();
    }

    public Tutor? BuscarPorId(int id)
    {
        return _repository.BuscarPorId(id);
    }

    public void Cadastrar(Tutor tutor)
    {
        Validar(tutor);
        _repository.Adicionar(tutor);
    }

    public void Atualizar(Tutor tutor)
    {
        Validar(tutor);
        _repository.Atualizar(tutor);
    }

    public void Excluir(Tutor tutor)
    {
        if (_repository.PossuiAnimais(tutor.Id))
        {
            throw new RegraDeNegocioException("Não é possível excluir um tutor que possui animais cadastrados.");
        }

        _repository.Excluir(tutor);
    }

    private void Validar(Tutor tutor)
    {
        if (string.IsNullOrWhiteSpace(tutor.Nome))
        {
            throw new RegraDeNegocioException("Informe o nome do tutor.");
        }

        if (string.IsNullOrWhiteSpace(tutor.Telefone))
        {
            throw new RegraDeNegocioException("Informe o telefone do tutor.");
        }

        var hoje = DateOnly.FromDateTime(DateTime.Today);

        if (tutor.DataNascimento < hoje.AddYears(-120))
        {
            throw new RegraDeNegocioException("Informe uma data de nascimento válida.");
        }

        if (tutor.DataNascimento > hoje.AddYears(-18))
        {
            throw new RegraDeNegocioException("O tutor precisa ter pelo menos 18 anos.");
        }
    }
}
