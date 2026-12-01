using ClinicaVeterinaria.Domain.Entidades;

namespace ClinicaVeterinaria.Domain.Interfaces;

public interface ITutorRepository
{
    List<Tutor> Listar();
    Tutor? BuscarPorId(int id);
    bool PossuiAnimais(int id);
    void Adicionar(Tutor tutor);
    void Atualizar(Tutor tutor);
    void Excluir(Tutor tutor);
}
