using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Domain.Entidades;

public class Animal
{
    public int Id { get; set; }

    public string Nome { get; set; } = "";

    [Display(Name = "Espécie")]
    public string Especie { get; set; } = "";

    [Display(Name = "Peso (kg)")]
    public decimal Peso { get; set; }

    [Display(Name = "Tutor")]
    public int TutorId { get; set; }

    public Tutor? Tutor { get; set; }
}
