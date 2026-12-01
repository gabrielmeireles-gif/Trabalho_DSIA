using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Domain.Entidades;

public class Tutor
{
    public int Id { get; set; }

    public string Nome { get; set; } = "";

    public string Telefone { get; set; } = "";

    [Display(Name = "Data de nascimento")]
    [DataType(DataType.Date)]
    public DateOnly DataNascimento { get; set; }

    public List<Animal> Animais { get; set; } = new();
}
