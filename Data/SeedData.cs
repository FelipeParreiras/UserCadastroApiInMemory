using UserCadastroApiInMemory.Models;

namespace UserCadastroApiInMemory.Data;

public static class SeedData
{
    public static void EnsureSeed(AppDbContext db)
    {
        if (db.Users.Any()) return;

        // Primeiro registro para testes
        db.Users.Add(new User
        {
            Nome = "Felipe Luiz Parreiras Lima",
            Email = "felipe.parreiras04@gmail.com",
            Senha = "Senha@123",
            CodigoPessoa = "1412545",
            LembreteSenha = "Dica: minha senha começa com Senha",
            Idade = 22,
            Sexo = "Masculino"
        });

        // Segundo registro apenas para facilitar os testes
        db.Users.Add(new User
        {
            Nome = "Maria Silva",
            Email = "maria.silva@gmail.com",
            Senha = "Maria@123",
            CodigoPessoa = "1412546",
            LembreteSenha = "Meu nome",
            Idade = 30,
            Sexo = "Feminino"
        });

        db.SaveChanges();
    }
}
