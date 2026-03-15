using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Projetinho_Maromba
{
    public partial class FrmInstrutor : Form
    {
        public FrmInstrutor(string nome)
        {
            InitializeComponent();
            lblInstrutor.Text = "Olá, " + nome + "!";
            ListarAlunos();
        }

        private void ListarAlunos()
        {
            try
            {
                listAlunos.Items.Clear();
                using (var conexao = Conexao.Conectar())
                {
                    conexao.Open();
                    string sql = "SELECT id, nome FROM alunos";
                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        var item = new ListViewItem(new string[]
                        {
                    dr["id"].ToString(),
                    dr["nome"].ToString()
                        });
                        listAlunos.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar alunos: " + ex.Message);
            }
        }

        private void btnAdicionarAluno_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conexao = Conexao.Conectar())
                {
                    conexao.Open();
                    string sql = "INSERT INTO alunos (nome, peso_atual, meta_peso, imc) VALUES (@n,@p,@m,@i)";
                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@n", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(txtPeso.Text));
                    cmd.Parameters.AddWithValue("@m", Convert.ToDecimal(txtMeta.Text));
                    cmd.Parameters.AddWithValue("@i", Convert.ToDecimal(txtIMC.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Aluno adicionado.");
                    ListarAlunos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao adicionar: " + ex.Message);
            }
        }

        private void btnAtualizarAluno_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conexao = Conexao.Conectar())
                {
                    conexao.Open();
                    string sql = "UPDATE alunos SET nome=@n, peso_atual=@p, meta_peso=@m, imc=@i WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@n", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(txtPeso.Text));
                    cmd.Parameters.AddWithValue("@m", Convert.ToDecimal(txtMeta.Text));
                    cmd.Parameters.AddWithValue("@i", Convert.ToDecimal(txtIMC.Text));
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Aluno atualizado.");
                    ListarAlunos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
            }
        }

        private void btnExcluirAluno_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conexao = Conexao.Conectar())
                {
                    conexao.Open();
                    string sql = "DELETE FROM alunos WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Aluno excluído.");
                    ListarAlunos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }

        private void btnAdicionarTreino_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. ADICIONE UMA VERIFICAÇÃO SIMPLES
                if (string.IsNullOrWhiteSpace(txtId.Text) || !int.TryParse(txtId.Text, out int idAluno))
                {
                    MessageBox.Show("Preencha um ID de Aluno válido para adicionar o treino.", "Erro de Validação");
                    return;
                }

                using (var conexao = Conexao.Conectar())
                {
                    conexao.Open();
                    // A sua SQL:
                    string sql = "INSERT INTO treinos (id_aluno, dia_semana, descricao) VALUES (@id_aluno, @dia, @desc)";

                    MySqlCommand cmd = new MySqlCommand(sql, conexao);

                    // 2. USE A VARIÁVEL VALIDADOS idAluno
                    cmd.Parameters.AddWithValue("@id_aluno", idAluno);

                    // O nome do parâmetro deve ser consistente com o SQL, ou seja, "@id_aluno"
                    // Se você usou @id no SQL original (como na imagem), use @id:
                    // cmd.Parameters.AddWithValue("@id", idAluno);

                    cmd.Parameters.AddWithValue("@dia", txtDia.Text.Trim());
                    cmd.Parameters.AddWithValue("@desc", txtDescricao.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Treino adicionado.");

                    // Opcional: Limpar os campos após adicionar
                    txtDia.Clear();
                    txtDescricao.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao adicionar treino: " + ex.Message);
            }
        }

        private void FrmInstrutor_Load(object sender, EventArgs e)
        {
            // Configuração visual do ListView
            listAlunos.View = View.Details;        // Mostra colunas
            listAlunos.FullRowSelect = true;       // Seleciona a linha toda
            listAlunos.GridLines = true;           // Mostra linhas de grade
            listAlunos.MultiSelect = false;        // Impede selecionar vários alunos

            // Define as colunas
            listAlunos.Columns.Clear();
            listAlunos.Columns.Add("ID", 80, HorizontalAlignment.Left);
            listAlunos.Columns.Add("Nome", 200, HorizontalAlignment.Left);

            // (Opcional) Chama o método de listagem automática ao abrir
            ListarAlunos();
        }

        private void listAlunos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
