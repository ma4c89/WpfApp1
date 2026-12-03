
using Npgsql;
using System;
using System.Collections.Generic;
using System.Windows.Documents;

namespace WpfApp1
{
    internal class Estoque
    {
        private ConexaoString conexao =
            new ConexaoString();

        public void CadastrarProduto(Produto produto)
        {
            using (NpgsqlConnection conn =
                new NpgsqlConnection(conexao.ObterConexao()))
            {
                conn.Open();

                string sql = @"INSERT INTO produtos
                    (nome, descricao, preco, quantidade, estoque_minimo)
                    VALUES
                    (@nome, @descricao, @preco, @quantidade, @estoque_minimo)";

                using (NpgsqlCommand cmd =
                    new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nome", produto.Nome);
                    cmd.Parameters.AddWithValue("@descricao",
                        (object)produto.Descricao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@preco", produto.Preco);
                    cmd.Parameters.AddWithValue("@quantidade",
                        produto.Quantidade);
                    cmd.Parameters.AddWithValue("@estoque_minimo",
                        produto.EstoqueMinimo);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Produto> ListarProdutos()
        {
            List<Produto> produtos = new List<Produto>();

            using (NpgsqlConnection conn =
                new NpgsqlConnection(conexao.ObterConexao()))
            {
                conn.Open();

                string sql = "SELECT * FROM produtos";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Produto produto = new Produto();

                        produto.Id = reader.GetInt32(0);
                        produto.Nome = reader.GetString(1);
                        produto.Descricao = reader.IsDBNull(2) ? null : reader.GetString(2);
                        produto.Preco = reader.GetDecimal(3);
                        produto.Quantidade = reader.GetInt32(4);
                        produto.EstoqueMinimo = reader.GetInt32(5);
                        produto.DataCadastro = reader.GetDateTime(6);

                        produtos.Add(produto);
                    }
                }
            }

            return produtos;

        }

        public void RegistrarEntrada(int produtoId, int quantidade)
        {
            using (NpgsqlConnection conn =
                new NpgsqlConnection(conexao.ObterConexao()))
            {
                conn.Open();

                string sql = @"
            UPDATE produtos
            SET quantidade = quantidade + @quantidade
            WHERE id = @id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@quantidade", quantidade);
                    cmd.Parameters.AddWithValue("@id", produtoId);

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado == 0)
                    {
                        throw new Exception("Produto não encontrado.");
                    }
                }
            }
        }

        public void RegistrarSaida(int produtoId, int quantidade)
        {
            using (NpgsqlConnection conn =
                new NpgsqlConnection(conexao.ObterConexao()))
            {
                conn.Open();

                string sql = @"
            UPDATE produtos
            SET quantidade = quantidade - @quantidade
            WHERE id = @id
            AND quantidade >= @quantidade";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@quantidade", quantidade);
                    cmd.Parameters.AddWithValue("@id", produtoId);

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado == 0)
                    {
                        throw new Exception(
                            "Produto não encontrado ou estoque insuficiente.");
                    }
                }
            }
        }
    }
}
