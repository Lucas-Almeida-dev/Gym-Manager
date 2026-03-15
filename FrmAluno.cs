using System.Globalization;
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Projetinho_Maromba
{
    public partial class FrmAluno : Form
    {
        private string nomeAluno;
        public FrmAluno(string nome)
        {
            InitializeComponent();
            nomeAluno = nome;
            lblNome.Text = "Olá, " + nomeAluno + "!";
            CarregarTreinos();
            CarregarProgresso();
        }

        private void CarregarTreinos()
        {
            try
            {
                using (var conexao = Conexao.Conectar())
                {
                    conexao.Open();
                    string sql = "SELECT treinos.dia_semana, treinos.descricao FROM treinos INNER JOIN alunos ON treinos.id_aluno = alunos.id WHERE alunos.nome=@n";
                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@n", nomeAluno);
                    MySqlDataReader dr = cmd.ExecuteReader();
                    listTreinos.Items.Clear();
                    while (dr.Read())
                    {
                        listTreinos.Items.Add($"{dr["dia_semana"]}: {dr["descricao"]}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar treinos: " + ex.Message);
            }
        }

        private void CarregarProgresso()
        {
            try
            {
                using (var conexao = Conexao.Conectar())
                {
                    conexao.Open();
                    string sql = "SELECT peso_atual, meta_peso, imc FROM alunos WHERE nome=@n";
                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@n", nomeAluno);
                    MySqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        lblPeso.Text = "Peso Atual: " + dr["peso_atual"].ToString() + " kg";
                        lblMeta.Text = "Meta: " + dr["meta_peso"].ToString() + " kg";
                        lblIMC.Text = "IMC: " + dr["imc"].ToString();
                        // barra de progresso simples
                        decimal peso = 0, meta = 0;
                        decimal.TryParse(dr["peso_atual"].ToString(), out peso);
                        decimal.TryParse(dr["meta_peso"].ToString(), out meta);
                        if (meta > 0)
                        {
                            int perc = (int)(100 - ((peso - meta) / meta * 100));
                            if (perc < 0) perc = 0;
                            if (perc > 100) perc = 100;
                            progressBarProgresso.Value = perc;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar progresso: " + ex.Message);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmAluno_Load(object sender, EventArgs e)
        {
        
        }
    }
}
