using ClinicaVeterinaria.Domain.Entidades;

namespace ClinicaVeterinaria.Domain.Interfaces;

public interface IAnimalRepository
{
    List<Animal> Listar();
    Animal? BuscarPorId(int id);
    void Adicionar(Animal animal);
    void Atualizar(Animal animal);
    void Excluir(Animal animal);
}
