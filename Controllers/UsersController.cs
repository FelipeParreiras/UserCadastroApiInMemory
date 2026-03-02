using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserCadastroApiInMemory.Data;
using UserCadastroApiInMemory.DTOs;
using UserCadastroApiInMemory.Models;

namespace UserCadastroApiInMemory.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    // POST: api/users
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var exists = await _db.Users.AnyAsync(u => u.Email == dto.Email);
        if (exists) return Conflict(new { message = "Já existe usuário com este e-mail." });

        var user = new User
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Senha = dto.Senha,
            CodigoPessoa = dto.CodigoPessoa,
            LembreteSenha = dto.LembreteSenha,
            Idade = dto.Idade,
            Sexo = dto.Sexo
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByEmail), new { email = user.Email }, user);
    }

    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        var users = await _db.Users
            .OrderBy(u => u.Id)
            .ToListAsync();

        return Ok(users);
    }

    // GET: api/users/{email}
    [HttpGet("{email}")]
    public async Task<ActionResult<User>> GetByEmail([FromRoute] string email)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return NotFound(new { message = "Usuário não encontrado." });

        return Ok(user);
    }

    // PUT: api/users/{email}
    [HttpPut("{email}")]
    public async Task<IActionResult> Update([FromRoute] string email, [FromBody] UpdateUserDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return NotFound(new { message = "Usuário não encontrado." });

        // Se trocar e-mail, checar duplicidade
        if (!string.Equals(email, dto.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailTaken = await _db.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailTaken) return Conflict(new { message = "Novo e-mail já está em uso." });
        }

        user.Nome = dto.Nome;
        user.Email = dto.Email;
        user.Senha = dto.Senha;
        user.CodigoPessoa = dto.CodigoPessoa;
        user.LembreteSenha = dto.LembreteSenha;
        user.Idade = dto.Idade;
        user.Sexo = dto.Sexo;

        await _db.SaveChangesAsync();
        return Ok(user);
    }

    // PATCH: api/users/{email}
    [HttpPatch("{email}")]
    public async Task<IActionResult> Patch([FromRoute] string email, [FromBody] PatchUserDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return NotFound(new { message = "Usuário não encontrado." });

        if (dto.Nome is not null) user.Nome = dto.Nome;
        if (dto.Senha is not null) user.Senha = dto.Senha;
        if (dto.CodigoPessoa is not null) user.CodigoPessoa = dto.CodigoPessoa;
        if (dto.LembreteSenha is not null) user.LembreteSenha = dto.LembreteSenha;
        if (dto.Idade.HasValue) user.Idade = dto.Idade.Value;
        if (dto.Sexo is not null) user.Sexo = dto.Sexo;

        if (dto.Email is not null && !string.Equals(dto.Email, user.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailTaken = await _db.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailTaken) return Conflict(new { message = "Novo e-mail já está em uso." });
            user.Email = dto.Email;
        }

        // validações básicas (opcional): garante que não ficou vazio
        if (string.IsNullOrWhiteSpace(user.Nome) ||
            string.IsNullOrWhiteSpace(user.Email) ||
            string.IsNullOrWhiteSpace(user.Senha) ||
            string.IsNullOrWhiteSpace(user.CodigoPessoa) ||
            string.IsNullOrWhiteSpace(user.Sexo))
        {
            return BadRequest(new { message = "PATCH resultou em campos obrigatórios vazios." });
        }

        await _db.SaveChangesAsync();
        return Ok(user);
    }

    // DELETE: api/users/{email}
    [HttpDelete("{email}")]
    public async Task<IActionResult> Delete([FromRoute] string email)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return NotFound(new { message = "Usuário não encontrado." });

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
