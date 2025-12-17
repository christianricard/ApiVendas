# 🚀 ApiVendas

API REST desenvolvida em **ASP.NET Core** com **MySQL**, utilizando **Entity Framework Core**, autenticação **JWT** e arquitetura em camadas.

## 📌 Funcionalidades

- Cadastro e login de usuários
- Autenticação com JWT
- Controle de acesso com Authorization
- CRUD de Produtos
- CRUD de Clientes
- CRUD de Pedidos
- Relacionamentos entre entidades
- Validações com DataAnnotations
- Swagger integrado

## 🛠️ Tecnologias Utilizadas

- ASP.NET Core
- Entity Framework Core
- MySQL
- JWT (JSON Web Token)
- Swagger / OpenAPI
- C#

## 🏗️ Arquitetura

O projeto segue separação de responsabilidades:

- Controllers
- Services
- Repositories
- DTOs
- Models
- Data

## 🔐 Autenticação

- Login gera token JWT
- Endpoints protegidos com `[Authorize]`
- Roles para controle de acesso

## ▶️ Como Executar o Projeto

1. Clone o repositório:
```bash
git clone https://github.com/seu-usuario/ApiVendas.git
