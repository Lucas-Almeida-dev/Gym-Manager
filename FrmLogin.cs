using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Projetinho_Maromba
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha email e senha.");
                return;
            }
            try
            {
                using (var conexao = Conexao.Conectar())
                {
                    conexao.Open();
                    string sql = "SELECT * FROM usuarios WHERE email=@e AND senha=@s";
                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", txtSenha.Text.Trim());
                    var leitor = cmd.ExecuteReader();
                    if (leitor.Read())
                    {
                        string tipo = leitor["tipo"].ToString();
                        string nome = leitor["nome"].ToString();
                        if (tipo == "Aluno")
                        {
                            var f = new FrmAluno(nome);
                            f.Show();
                        }
                        else
                        {
                            var f = new FrmInstrutor(nome);
                            f.Show();
                        }
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Usuário ou senha incorretos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar: " + ex.Message);
            }
        }

        private void FrmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
