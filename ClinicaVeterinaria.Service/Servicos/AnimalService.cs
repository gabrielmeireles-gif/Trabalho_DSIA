using ClinicaVeterinaria.Domain.Entidades;
using ClinicaVeterinaria.Domain.Excecoes;
using ClinicaVeterinaria.Domain.Interfaces;

namespace ClinicaVeterinaria.Service.Servicos;

public class AnimalService
{
    private readonly IAnimalRepository _repository;
    private readonly ITutorRepository _tutorRepository;

    public AnimalService(IAnimalRepository repository, ITutorRepository tutorRepository)
    {
        _repository = repository;
        _tutorRepository = tutorRepository;
    }

    public List<Animal> Listar()
    {
        return _repository.Listar();
    }

    public Animal? BuscarPorId(int id)
    {
        return _repository.BuscarPorId(id);
    }

    public void Cadastrar(Animal animal)
    {
        Validar(animal);
        _repository.Adicionar(animal);
    }

    public void Atualizar(Animal animal)
    {
        Validar(animal);
        _repository.Atualizar(animal);
    }

    public void Excluir(Animal animal)
    {
        _repository.Excluir(animal);
    }

    private void Validar(Animal animal)
    {
        if (string.IsNullOrWhiteSpace(animal.Nome))
        {
            throw new RegraDeNegocioException("Informe o nome do animal.");
        }

        if (string.IsNullOrWhiteSpace(animal.Especie))
        {
            throw new RegraDeNegocioException("Informe a espécie do animal.");
        }

        if (animal.Peso < 0.01m || animal.Peso > 2000)
        {
            throw new RegraDeNegocioException("O peso deve ser maior que zero e no máximo 2000 kg.");
        }

        if (_tutorRepository.BuscarPorId(animal.TutorId) == null)
        {
            throw new RegraDeNegocioException("O tutor informado não existe.");
        }
    }
}
