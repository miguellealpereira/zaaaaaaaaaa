using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AchadosPerdidos
{
    public partial class FormItens : Form
    {
        // guarda o Id do item selecionado na grade (0 = nenhum)
        int idSelecionado = 0;

        public FormItens()
        {
            InitializeComponent();
        }

        private void FormItens_Load(object sender, EventArgs e)
        {
            cmbCategoria.SelectedIndex = 0;
            LimparCampos();
            CarregarItens();
        }

        // ---------- CONSULTA (R do CRUD) ----------
        private void CarregarItens()
        {
            try
            {
                SqlConnection con = Conexao.Conectar();
                string sql = "SELECT Id, Descricao, Categoria, Local, EncontradoPor, DataAchado, Status " +
                             "FROM Itens " +
                             "ORDER BY Id DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable tabela = new DataTable();
                da.Fill(tabela);
                dgvItens.DataSource = tabela;
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao consultar: " + erro.Message);
            }
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            txtDescricao.Text = "";
            txtLocal.Text = "";
            txtEncontradoPor.Text = "";
            cmbCategoria.SelectedIndex = 0;
            dtpData.Value = DateTime.Now;
            txtStatus.Text = "Disponível";
            txtDescricao.Focus();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        // ---------- INCLUIR (C do CRUD) ----------
        private void btnIncluir_Click(object sender, EventArgs e)
        {
            if (txtDescricao.Text == "" || txtLocal.Text == "" || txtEncontradoPor.Text == "")
            {
                MessageBox.Show("Preencha descrição, local e quem encontrou!");
                return;
            }

            try
            {
                SqlConnection con = Conexao.Conectar();
                con.Open();
                string sql = "INSERT INTO Itens (Descricao, Categoria, Local, EncontradoPor, DataAchado, Status) " +
                             "VALUES (@descricao, @categoria, @local, @encontrado, @data, 'Disponível')";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@descricao", txtDescricao.Text);
                cmd.Parameters.AddWithValue("@categoria", cmbCategoria.Text);
                cmd.Parameters.AddWithValue("@local", txtLocal.Text);
                cmd.Parameters.AddWithValue("@encontrado", txtEncontradoPor.Text);
                cmd.Parameters.AddWithValue("@data", dtpData.Value.Date);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Item cadastrado!");
                LimparCampos();
                CarregarItens();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao incluir: " + erro.Message);
            }
        }

        // ---------- ALTERAR (U do CRUD) ----------
        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um item na lista!");
                return;
            }
            if (txtDescricao.Text == "" || txtLocal.Text == "" || txtEncontradoPor.Text == "")
            {
                MessageBox.Show("Preencha descrição, local e quem encontrou!");
                return;
            }

            try
            {
                SqlConnection con = Conexao.Conectar();
                con.Open();
                string sql = "UPDATE Itens SET Descricao = @descricao, Categoria = @categoria, " +
                             "Local = @local, EncontradoPor = @encontrado, DataAchado = @data " +
                             "WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@descricao", txtDescricao.Text);
                cmd.Parameters.AddWithValue("@categoria", cmbCategoria.Text);
                cmd.Parameters.AddWithValue("@local", txtLocal.Text);
                cmd.Parameters.AddWithValue("@encontrado", txtEncontradoPor.Text);
                cmd.Parameters.AddWithValue("@data", dtpData.Value.Date);
                cmd.Parameters.AddWithValue("@id", idSelecionado);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Item alterado!");
                LimparCampos();
                CarregarItens();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao alterar: " + erro.Message);
            }
        }

        // ---------- EXCLUIR (D do CRUD) ----------
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um item na lista!");
                return;
            }

            DialogResult resposta = MessageBox.Show("Excluir esse item?", "Excluir", MessageBoxButtons.YesNo);
            if (resposta == DialogResult.No)
            {
                return;
            }

            try
            {
                SqlConnection con = Conexao.Conectar();
                con.Open();

                // se o item ja tem retirada registrada, nao pode apagar (guarda o historico)
                string sqlConta = "SELECT COUNT(*) FROM Retiradas WHERE ItemId = @id";
                SqlCommand cmdConta = new SqlCommand(sqlConta, con);
                cmdConta.Parameters.AddWithValue("@id", idSelecionado);
                int total = Convert.ToInt32(cmdConta.ExecuteScalar());

                if (total > 0)
                {
                    con.Close();
                    MessageBox.Show("Esse item tem retirada no histórico. Cancele a retirada antes de excluir.");
                    return;
                }

                string sql = "DELETE FROM Itens WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idSelecionado);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Item excluído!");
                LimparCampos();
                CarregarItens();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao excluir: " + erro.Message);
            }
        }

        // ---------- REGISTRAR RETIRADA ----------
        private void btnRegistrarRetirada_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um item na lista!");
                return;
            }
            if (txtStatus.Text != "Disponível")
            {
                MessageBox.Show("Esse item já foi retirado!");
                return;
            }

            FormRetirada f = new FormRetirada(idSelecionado, txtDescricao.Text);
            f.ShowDialog();

            LimparCampos();
            CarregarItens();
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            FormHistorico f = new FormHistorico();
            f.ShowDialog();
            CarregarItens();
        }


        // ao clicar numa linha da grade, preenche os campos
        private void dgvItens_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow linha = dgvItens.Rows[e.RowIndex];
            idSelecionado = Convert.ToInt32(linha.Cells["Id"].Value);
            txtDescricao.Text = linha.Cells["Descricao"].Value.ToString();
            cmbCategoria.Text = linha.Cells["Categoria"].Value.ToString();
            txtLocal.Text = linha.Cells["Local"].Value.ToString();
            txtEncontradoPor.Text = linha.Cells["EncontradoPor"].Value.ToString();
            dtpData.Value = Convert.ToDateTime(linha.Cells["DataAchado"].Value);
            txtStatus.Text = linha.Cells["Status"].Value.ToString();
        }
    }
}
