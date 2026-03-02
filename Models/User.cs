using System.ComponentModel.DataAnnotations;

namespace UserCadastroApiInMemory.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Senha { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string CodigoPessoa { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? LembreteSenha { get; set; }

    [Range(0, 150)]
    public int Idade { get; set; }

    [Required, MaxLength(20)]
    public string Sexo { get; set; } = string.Empty;
}
