using ClinicaVeterinaria.Data.Contexto;
using ClinicaVeterinaria.Domain.Entidades;
using ClinicaVeterinaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVeterinaria.Data.Repositorios;

public class AnimalRepository : IAnimalRepository
{
    private readonly ClinicaContext _context;

    public AnimalRepository(ClinicaContext context)
    {
        _context = context;
    }

    public List<Animal> Listar()
    {
        return _context.Animais.AsNoTracking().Include(a => a.Tutor).OrderBy(a => a.Nome).ToList();
    }

    public Animal? BuscarPorId(int id)
    {
        return _context.Animais.AsNoTracking().Include(a => a.Tutor).FirstOrDefault(a => a.Id == id);
    }

    public void Adicionar(Animal animal)
    {
        _context.Animais.Add(animal);
        _context.SaveChanges();
    }

    public void Atualizar(Animal animal)
    {
        _context.Animais.Update(animal);
        _context.SaveChanges();
    }

    public void Excluir(Animal animal)
    {
        _context.Animais.Remove(animal);
        _context.SaveChanges();
    }
}
