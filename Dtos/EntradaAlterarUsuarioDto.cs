namespace Projeto_Final_API_Usuarios.Dtos;

public class EntradaAlterarUsuarioDto
{
    public string? Nome { get; set; }
    private string? _email;
    // Tratar o e-mail como case insensitive
    public string? Email
    {
        get => _email;
        set => _email = value?.ToLowerInvariant();
    }
    public string? Cargo { get; set; }
}
