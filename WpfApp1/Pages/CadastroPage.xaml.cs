
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class CadastroPage : Page
    {
        public CadastroPage()
        {
            InitializeComponent();
        }

        private void BtnCadastrar_Click(object sender, RoutedEventArgs e)
        {
            // Verificar campos obrigatórios
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtPreco.Text) ||
                string.IsNullOrWhiteSpace(txtQuantidade.Text) ||
                string.IsNullOrWhiteSpace(txtEstoqueMinimo.Text))
            {
                MessageBox.Show(
                    "Preencha todos os campos obrigatórios.",
                    "Atenção",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Converter os valores
            bool precoValido = decimal.TryParse(
                txtPreco.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.GetCultureInfo("pt-BR"),
                out decimal preco);

            bool quantidadeValida = int.TryParse(
                txtQuantidade.Text.Trim(),
                out int quantidade);

            bool estoqueMinimoValido = int.TryParse(
                txtEstoqueMinimo.Text.Trim(),
                out int estoqueMinimo);

            // Validar conversões
            if (!precoValido || !quantidadeValida || !estoqueMinimoValido)
            {
                MessageBox.Show(
                    "Verifique o preço e as quantidades informadas.",
                    "Dados inválidos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Validar valores
            if (preco <= 0 || quantidade < 0 || estoqueMinimo < 0)
            {
                MessageBox.Show(
                    "O preço deve ser maior que zero e as quantidades não podem ser negativas.",
                    "Valores inválidos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            try
            {
                // Criar objeto Produto
                Produto produto = new Produto
                {
                    Nome = txtNome.Text.Trim(),
                    Descricao = string.IsNullOrWhiteSpace(txtDescricao.Text)
                        ? null
                        : txtDescricao.Text.Trim(),

                    Preco = preco,
                    Quantidade = quantidade,
                    EstoqueMinimo = estoqueMinimo
                };

                // Cadastrar no PostgreSQL
                Estoque estoque = new Estoque();

                estoque.CadastrarProduto(produto);

                MessageBox.Show(
                    "Produto cadastrado com sucesso!",
                    "Sucesso",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Limpar campos
                txtNome.Clear();
                txtDescricao.Clear();
                txtPreco.Clear();
                txtQuantidade.Clear();
                txtEstoqueMinimo.Clear();

                txtNome.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao cadastrar produto:\n" + ex.Message,
                    "Erro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow janela)
            {
                janela.VoltarMenu();
            }
        }
    }
}
