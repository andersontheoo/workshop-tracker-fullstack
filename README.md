# Workshop Tracker Fullstack

Sistema fullstack para gerenciamento de workshops e colaboradores, desenvolvido com:

- Angular
- ASP.NET Core
- Entity Framework Core
- SQL Server

## Funcionalidades

### Workshops
- Listar workshops
- Visualizar detalhes do workshop
- Exibir colaboradores inscritos

### Colaboradores
- Listar colaboradores
- Inscrever colaborador em workshop
- Remover colaborador do workshop

## Tecnologias

### Frontend
- Angular Standalone Components
- TypeScript
- Angular Router
- FormsModule

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- CORS configurado
- Serialização JSON com IgnoreCycles

---

# Estrutura do Projeto

```bash
backend/
 └── WorkshopApi/

frontend/
 └── workshop-tracker-front/
```

---

# Como executar o projeto

## Backend

Acesse:

```bash
cd backend/WorkshopApi
```

Instale dependências:

```bash
dotnet restore
```

Execute:

```bash
dotnet run
```

API disponível em:

```bash
https://localhost:xxxx
```

---

## Frontend

Acesse:

```bash
cd frontend/workshop-tracker-front
```

Instale dependências:

```bash
npm install
```

Execute:

```bash
ng serve
```

Aplicação disponível em:

```bash
http://localhost:4200
```

---

# Relacionamento Many-to-Many

O projeto utiliza uma tabela intermediária:

- ColaboradorWorkshop

Relacionando:
- Workshop
- Colaborador

---

# Melhorias futuras

- Autenticação JWT
- Paginação
- Busca
- Docker
- Deploy
- Testes automatizados
- DTOs
- Toast notifications
- Loading spinner

---

# Autor

Anderson Theoo