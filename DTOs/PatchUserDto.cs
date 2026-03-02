using System.ComponentModel.DataAnnotations;

namespace UserCadastroApiInMemory.DTOs;

// PATCH parcial (qualquer campo opcional)
public class PatchUserDto
{
    [MaxLength(120)]
    public string? Nome { get; set; }

    [EmailAddress, MaxLength(180)]
    public string? Email { get; set; }

    [MaxLength(200)]
    public string? Senha { get; set; }

    [MaxLength(60)]
    public string? CodigoPessoa { get; set; }

    [MaxLength(200)]
    public string? LembreteSenha { get; set; }

    [Range(0, 150)]
    public int? Idade { get; set; }

    [MaxLength(20)]
    public string? Sexo { get; set; }
}
