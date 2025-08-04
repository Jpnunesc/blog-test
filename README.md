# 📝 SimpleBlog

Sistema de blog simples desenvolvido em **.NET 9**, que permite aos usuários registrar, autenticar, criar, editar e visualizar postagens de blog. A aplicação segue os princípios **SOLID**, utiliza o padrão **CQRS com MediatR**, **FluentValidation** para validação, **Entity Framework Core** com **Unit of Work** para persistência e **WebSockets** para notificações em tempo real. 

---

## 🎯 Objetivo

O objetivo do projeto é demonstrar boas práticas de desenvolvimento backend com .NET moderno, organizando a aplicação de forma modular e escalável, usando as principais tecnologias do ecossistema .NET.

---

## ⚙️ Tecnologias Utilizadas

- [.NET 9](https://dotnet.microsoft.com/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [MediatR](https://github.com/jbogard/MediatR)
- [FluentValidation](https://docs.fluentvalidation.net/)
- [Swashbuckle (Swagger)](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- WebSockets (SignalR ou implementação personalizada)
- JWT para autenticação
- Unit of Work + Repositório

---

## ✅ Regras da Aplicação

### 📌 Autenticação
- Registro de usuários com login e senha.
- Autenticação via JWT Token.
- Endpoint para refresh token.

### 📌 Gerenciamento de Usuários
- Listagem de usuários por ID.
- Listagem das postagens criadas por um usuário específico.

### 📌 Postagens
- Usuários autenticados podem:
  - Criar postagens.
  - Atualizar suas próprias postagens.
  - Excluir postagens.
- Qualquer visitante pode visualizar postagens.

### 📌 Notificações em Tempo Real
- A cada nova postagem criada, uma notificação é enviada via WebSocket para todos os clientes conectados.

### 📌 Padrões Aplicados
- Princípios **SOLID**
- Padrão de projeto **CQRS**
- Responsabilidade única para comandos, queries, validações e serviços
- Padrão **Repository + Unit of Work**
- Separação clara entre camadas: `Domain`, `Application`, `Infrastructure`, `WebApi`

---

## 🏗️ Estrutura da Solução

### Arquiteture Tree

SimpleBlog/
│
├── Domain/
│   ├── Entities/
│   │   ├── UserEntity.cs
│   │   └── PostEntity.cs
│   └── Enums/
│       └── RoleEnum.cs
│
├── Abstractions/
│   ├── Interfaces/
│   │   └── Repositories/
│   │       ├── IUserRepository.cs
│   │       ├── IBaseEFRepository.cs
│   │       ├── IUnitOfWork.cs
│   │       └── IPostRepository.cs
│   └── InputOutput/
│       ├── Auth/
│       │   ├── LoginUserInput.cs
│       │   └── LoginUserOutput.cs
│       ├── User/
│       │   ├── RegisterUserInput.cs
│       │   └── RegisterUserOutput.cs
│       ├── Post/
│       │   ├── CreatePostInput.cs
│       │   ├── CreatePostOutput.cs
│       │   ├── UpdatePostInput.cs
│       │   ├── UpdatePostOutput.cs
│       │   ├── DeletePostInput.cs
│       │   └── PostResponse.cs
│       └── Notification/
│           ├── SendNotificationInput.cs
│           └── NotificationResponse.cs
│
├── Application/
│   ├── Resources/
│   │   ├── AuthResource.resx
│   │   ├── UserResource.resx
│   │   ├── PostResource.resx
│   │   └── NotificationResource.resx
│   └── Features/
│       ├── Auth/
│       │   ├── Commands/
│       │   │   ├── Authenticate/
│       │   │   │   ├── AuthenticateCommand.cs
│       │   │   │   ├── AuthenticateCommandHandler.cs
│       │   │   │   └── AuthenticateValidation.cs
│       │   │   └── RefreshToken/
│       │   │       ├── RefreshTokenCommand.cs
│       │   │       ├── RefreshTokenCommandHandler.cs
│       │   │       └── RefreshTokenValidation.cs
│       │   └── Interfaces/
│       │       └── IAuthService.cs
│       ├── User/
│       │   ├── Commands/
│       │   │   ├── Register/
│       │   │   │   ├── RegisterCommand.cs
│       │   │   │   ├── RegisterCommandHandler.cs
│       │   │   │   └── RegisterValidation.cs
│       │   │   └── Login/
│       │   │       ├── LoginCommand.cs
│       │   │       ├── LoginCommandHandler.cs
│       │   │       └── LoginValidation.cs
│       │   └── Queries/
│       │       ├── GetUserById/
│       │       │   ├── GetUserByIdQuery.cs
│       │       │   ├── GetUserByIdQueryHandler.cs
│       │       │   └── GetUserByIdValidation.cs
│       │       └── GetPostsByUserId/
│       │           ├── GetPostsByUserIdQuery.cs
│       │           ├── GetPostsByUserIdQueryHandler.cs
│       │           └── GetPostsByUserIdValidation.cs
│       ├── Post/
│       │   ├── Commands/
│       │   │   ├── Create/
│       │   │   │   ├── CreatePostCommand.cs
│       │   │   │   ├── CreatePostCommandHandler.cs
│       │   │   │   └── CreatePostValidation.cs
│       │   │   ├── Update/
│       │   │   │   ├── UpdatePostCommand.cs
│       │   │   │   ├── UpdatePostCommandHandler.cs
│       │   │   │   └── UpdatePostValidation.cs
│       │   │   └── Delete/
│       │   │       ├── DeletePostCommand.cs
│       │   │       ├── DeletePostCommandHandler.cs
│       │   │       └── DeletePostValidation.cs
│       │   └── Queries/
│       │       ├── GetPostById/
│       │       │   ├── GetPostByIdQuery.cs
│       │       │   ├── GetPostByIdQueryHandler.cs
│       │       │   └── GetPostByIdValidation.cs
│       │       └── GetAllPosts/
│       │           ├── GetAllPostsQuery.cs
│       │           ├── GetAllPostsQueryHandler.cs
│       │           └── GetAllPostsValidation.cs
│       └── Notification/
│           ├── Commands/
│           │   └── Send/
│           │       ├── SendNotificationCommand.cs
│           │       ├── SendNotificationCommandHandler.cs
│           │       └── SendNotificationValidation.cs
│           └── Queries/
│               └── GetAllNotifications/
│                   ├── GetAllNotificationsQuery.cs
│                   ├── GetAllNotificationsQueryHandler.cs
│                   └── GetAllNotificationsValidation.cs
│
├── Infrastructure/
│   ├── Data/
│   │   ├── BlogDbContext.cs // Entity Framework DbContext with IUnitOfWork
│   │   └── Configurations/
│   │       ├── UserConfiguration.cs
│   │       └── PostConfiguration.cs
│   └── Repositories/
│       ├── UserRepository.cs
│       ├── BaseEFRepository.cs
│       └── PostRepository.cs
│
├── Api/
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── UserController.cs
    │   └── PostController.cs
    ├── Hubs/
    │   └── NotificationHub.cs
    ├── Program.cs
    │ 
	└── Extensions/
		├── Exceptions/
		│   ├── AppException.cs
		│   └── ValidationException.cs
		├── Results/
		│   ├── IResult.cs
		│   └── Result.cs
		└── Utils/
			├── PasswordHasher.cs
			└── JwtTokenGenerator.cs
