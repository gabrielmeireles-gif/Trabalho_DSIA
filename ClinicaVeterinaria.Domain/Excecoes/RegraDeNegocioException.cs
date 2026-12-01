namespace ClinicaVeterinaria.Domain.Excecoes;

public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem) : base(mensagem)
    {
    }
}
