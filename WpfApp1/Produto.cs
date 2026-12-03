
using System;

namespace WpfApp1
{
    internal class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public int EstoqueMinimo { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
