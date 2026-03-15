using MySql.Data.MySqlClient;

namespace Projetinho_Maromba
{
    public static class Conexao
    {
        private static string servidor = "localhost";
        private static string bancoDados = "bd_academia";
        private static string usuario = "root";
        private static string senha = ""; // ajuste conforme seu ambiente
        private static string stringConexao =
            $"server={servidor};database={bancoDados};uid={usuario};pwd={senha};";
        public static MySqlConnection Conectar()
        {
            return new MySqlConnection(stringConexao);
        }
    }
}
