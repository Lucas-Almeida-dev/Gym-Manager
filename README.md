# 🏋️ Projetinho Maromba

Sistema simples de gerenciamento de academia desenvolvido em **C# com Windows Forms (.NET 6)**.

O sistema permite o cadastro e gerenciamento de alunos, instrutores e treinos.

---

## 📚 Funcionalidades

- Cadastro de alunos
- Cadastro de instrutores
- Cadastro de treinos
- Integração com banco de dados MySQL

---

## ⚙️ Tecnologias utilizadas

- C#
- Windows Forms
- .NET 6
- MySQL / MariaDB
- MySql.Data (NuGet)

---

## 🚀 Como executar o projeto

1. Extraia o ZIP do projeto.
2. Abra o arquivo `Projetinho_Maromba.csproj` no **Visual Studio 2022**.
3. Restaure os pacotes NuGet (o Visual Studio sugerirá automaticamente).
4. Ajuste a string de conexão no arquivo `Conexao.cs` conforme seu ambiente MySQL/MariaDB.
5. Importe o script `bd_academia.sql` no seu servidor MySQL/MariaDB para criar o banco de dados.
6. Execute o projeto.

---

## 🗄️ Banco de Dados

O projeto utiliza **MySQL/MariaDB**.

O script `bd_academia.sql` cria:

- estrutura do banco
- tabelas
- dados de exemplo

---

## 🎯 Objetivo

Projeto acadêmico desenvolvido para praticar:

- Programação em C#
- Integração com banco de dados
- Desenvolvimento de aplicações desktop
