using ClinicaVeterinaria.Data.Contexto;
using ClinicaVeterinaria.Domain.Entidades;
using ClinicaVeterinaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVeterinaria.Data.Repositorios;

public class TutorRepository : ITutorRepository
{
    private readonly ClinicaContext _context;

    public TutorRepository(ClinicaContext context)
    {
        _context = context;
    }

    public List<Tutor> Listar()
    {
        return _context.Tutores.AsNoTracking().OrderBy(t => t.Nome).ToList();
    }

    public Tutor? BuscarPorId(int id)
    {
        return _context.Tutores.AsNoTracking().FirstOrDefault(t => t.Id == id);
    }

    public bool PossuiAnimais(int id)
    {
        return _context.Animais.Any(a => a.TutorId == id);
    }

    public void Adicionar(Tutor tutor)
    {
        _context.Tutores.Add(tutor);
        _context.SaveChanges();
    }

    public void Atualizar(Tutor tutor)
    {
        _context.Tutores.Update(tutor);
        _context.SaveChanges();
    }

    public void Excluir(Tutor tutor)
    {
        _context.Tutores.Remove(tutor);
        _context.SaveChanges();
    }
}
