# KRT Bank API

API para gerenciamento de contas bancárias.

## 🛠️ Tecnologias utilizadas

- .NET 8
- Entity Framework Core
- SQL Server
- Redis (opcional)
- Swagger
- xUnit
- Moq

## 📚 Endpoints

| Método | URL | Descrição |
|--------|-----|-----------|
| POST | `/api/accounts` | Criar nova conta |
| GET | `/api/accounts/{id}` | Buscar conta por ID |
| GET | `/api/accounts/cpf/{cpf}` | Buscar conta por CPF |
| GET | `/api/accounts` | Listar todas as contas |
| PUT | `/api/accounts/{id}` | Atualizar conta |
| DELETE | `/api/accounts/{id}` | Remover conta |
| PATCH | `/api/accounts/{id}/activate` | Ativar conta |
| PATCH | `/api/accounts/{id}/deactivate` | Desativar conta |