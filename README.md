# Projetinho_Maromba

Projeto Windows Forms em C# (.NET 6) para gerenciamento simples de academia.

## Como abrir no Visual Studio 2022

1. Extraia o ZIP.
2. Abra o arquivo `Projetinho_Maromba.csproj` com o Visual Studio 2022 (ou `File -> Open -> Project/Solution`).
3. Restaure os pacotes NuGet (Visual Studio sugerirá restaurar). O projeto usa `MySql.Data`.
4. Ajuste a string de conexão em `Conexao.cs` (usuário/senha/host) conforme seu ambiente MySQL/MariaDB.
5. Importe o script `bd_academia.sql` no seu servidor MySQL/MariaDB para criar o banco de dados e dados de exemplo.
6. Execute o projeto.

Se tiver dúvida sobre versão do pacote MySql.Data, abra `Manage NuGet Packages` e atualize se necessário.
