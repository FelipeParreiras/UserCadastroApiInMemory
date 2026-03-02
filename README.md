# UserCadastroApiInMemory (ASP.NET Core + EF Core InMemory)

API simples para CRUD de usuários usando Entity Framework Core com banco **InMemory**.

---

## ✅ Requisitos
- .NET SDK 8 instalado

---

## ▶️ Como rodar
```bash
dotnet restore
dotnet run
````

Abra o Swagger:

* [https://localhost:7091/swagger](https://localhost:7091/swagger)
* [http://localhost:5091/swagger](http://localhost:5091/swagger)

**Base URL (desenvolvimento):** [https://localhost:7091](https://localhost:7091) 

---

## 🧭 Rotas

Base: `/api/users`

* **POST** `/api/users` (criar)
* **GET** `/api/users` (listar todos)
* **GET** `/api/users/{email}` (buscar por e-mail)
* **PUT** `/api/users/{email}` (atualizar completo)
* **PATCH** `/api/users/{email}` (atualizar parcial)
* **DELETE** `/api/users/{email}` (deletar)

---

## 🧪 Testes do CRUD (Swagger/Postman)

Este projeto possui testes descritos no PDF **Testes_CRUD_UserCadastroApiInMemory** com exemplos e resultados esperados para **2 registros em cada tipo de rota**. 

> Observação: valide no Swagger que o registro persiste enquanto a aplicação está rodando (InMemory). 

---

### 1) Criação – POST `/api/users` (2 registros) 

**Registro 1**

```json
{
  "nome": "Felipe Luiz Parreiras Lima",
  "email": "felipe.parreiras04@gmail.com",
  "senha": "Senha@123",
  "codigoPessoa": "1412545",
  "lembreteSenha": "Dica: minha senha começa com Senha",
  "idade": 22,
  "sexo": "Masculino"
}
```

**Esperado:** `201 Created + JSON do usuário criado`

**Registro 2**

```json
{
  "nome": "Maria Silva",
  "email": "maria.silva@gmail.com",
  "senha": "Maria@123",
  "codigoPessoa": "1412546",
  "lembreteSenha": "Meu nome",
  "idade": 30,
  "sexo": "Feminino"
}
```

**Esperado:** `201 Created + JSON do usuário criado`

---

### 2) Leitura de todos – GET `/api/users` (2 execuções) 

1. **GET** `/api/users`
   **Esperado:** `200 OK + lista com pelo menos 2 usuários`

2. **GET** `/api/users` (após POST/PUT/PATCH)
   **Esperado:**
   `200 OK + lista (após POST/PUT/PATCH, refletindo as inclusões, alterações e exclusões realizadas nos registros durante os testes, demonstrando que o banco InMemory está persistindo os dados enquanto a aplicação permanece em execução)` 

---

### 3) Leitura por chave (e-mail) – GET `/api/users/{email}` (2 registros) 

1. **GET** `/api/users/felipe.parreiras04@gmail.com`
   **Esperado:** `200 OK + JSON do usuário 1`

2. **GET** `/api/users/maria.silva@gmail.com`
   **Esperado:** `200 OK + JSON do usuário 2`

---

### 4) Atualização completa – PUT `/api/users/{email}` (2 registros) 

1. **PUT** `/api/users/felipe.parreiras04@gmail.com`

```json
{
  "nome": "Felipe Luiz Parreiras Lima",
  "email": "felipe.parreiras04@gmail.com",
  "senha": "Senha@123",
  "codigoPessoa": "1412545",
  "lembreteSenha": "Dica: minha senha começa com Senha",
  "idade": 23,
  "sexo": "Masculino"
}
```

**Esperado:** `200 OK + JSON atualizado`

2. **PUT** `/api/users/maria.silva@gmail.com`

```json
{
  "nome": "Maria Silva",
  "email": "maria.silva@gmail.com",
  "senha": "Maria@123",
  "codigoPessoa": "1412546",
  "lembreteSenha": "Atualizado via PUT",
  "idade": 30,
  "sexo": "Outro"
}
```

**Esperado:** `200 OK + JSON atualizado`

---

### 5) Atualização parcial – PATCH `/api/users/{email}` (2 registros) 

1. **PATCH** `/api/users/felipe.parreiras04@gmail.com`

```json
{
  "LembreteSenha": "PATCH: dica alterada",
  "Idade": 24
}
```

**Esperado:** `200 OK + JSON atualizado (somente campos enviados)`

2. **PATCH** `/api/users/maria.silva@gmail.com`

```json
{
  "Nome": "Maria S. (PATCH)",
  "Senha": "NovaSenha@123"
}
```

**Esperado:** `200 OK + JSON atualizado`

---

### 6) Exclusão – DELETE `/api/users/{email}` (2 registros) 

1. **DELETE** `/api/users/felipe.parreiras04@gmail.com`
   **Esperado:** `204 No Content (usuário removido)`

2. **DELETE** `/api/users/maria.silva@gmail.com`
   **Esperado:** `204 No Content (usuário removido)`

---

### 7) Verificação pós-exclusão (opcional recomendado) 

* **GET** `/api/users/<email>`
  **Esperado:** `404 Not Found` após o DELETE
* **GET** `/api/users`
  **Esperado:** `200 OK + lista vazia (ou sem os deletados)`

**Explicação sucinta:** o banco InMemory mantém os dados apenas enquanto a aplicação está em execução. Ao reiniciar a API, os dados voltam ao estado do seed. 
