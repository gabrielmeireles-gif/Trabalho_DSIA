using ClinicaVeterinaria.Domain.Entidades;

namespace ClinicaVeterinaria.Web.Dtos;

public class AnimalDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Especie { get; set; } = "";
    public decimal Peso { get; set; }
    public int TutorId { get; set; }
    public string? NomeTutor { get; set; }

    public static AnimalDto DeAnimal(Animal animal)
    {
        return new AnimalDto
        {
            Id = animal.Id,
            Nome = animal.Nome,
            Especie = animal.Especie,
            Peso = animal.Peso,
            TutorId = animal.TutorId,
            NomeTutor = animal.Tutor?.Nome
        };
    }

    public Animal ParaAnimal()
    {
        return new Animal
        {
            Nome = Nome,
            Especie = Especie,
            Peso = Peso,
            TutorId = TutorId
        };
    }
}
