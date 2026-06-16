# APIs REST em .NET

Duas APIs REST em C# e ASP.NET Core (.NET 10), com documentação via Swagger.

## TarefasApi — CRUD de tarefas

API para gerenciar tarefas, com armazenamento em memória.

- `GET /api/tarefas` — lista todas as tarefas
- `GET /api/tarefas/{id}` — busca uma tarefa por id
- `POST /api/tarefas` — cria uma tarefa
- `PUT /api/tarefas/{id}` — atualiza uma tarefa
- `DELETE /api/tarefas/{id}` — remove uma tarefa

## CepApi — consulta de endereço por CEP

Consulta um endereço a partir do CEP, integrando com a API pública ViaCEP.

- `GET /api/endereco/{cep}` — consulta um CEP de 8 dígitos

## Como rodar

Requer o .NET SDK 10.

```bash
dotnet run --project TarefasApi   # http://127.0.0.1:5001/swagger
dotnet run --project CepApi       # http://127.0.0.1:5002/swagger
```

## Scripts SQL de exemplo

A pasta `sql/` traz scripts de exemplo (criação de tabelas, inserts e consultas), compatíveis com MySQL, como base para adicionar persistência no futuro.

## Tecnologias

C#, ASP.NET Core (.NET 10), Swagger, ViaCEP, SQL.
