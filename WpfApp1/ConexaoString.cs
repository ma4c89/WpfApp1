
using System;

namespace WpfApp1
{
    internal class ConexaoString
    {
        public string ObterConexao()
        {
            string senha = Environment.GetEnvironmentVariable("ESTOQUE_DB_PASSWORD");

            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new Exception("Senha do banco de dados não configurada.");
            }

            return "Host=localhost;" +
                   "Port=5432;" +
                   "Database=EstoqueDB;" +
                   "Username=postgres;" +
                   "Password=" + senha + ";";
        }
    }
}
