namespace Projetinho_Maromba
{
    partial class FrmInstrutor
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblInstrutor;
        private System.Windows.Forms.ListView listAlunos;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.TextBox txtMeta;
        private System.Windows.Forms.TextBox txtIMC;
        private System.Windows.Forms.Button btnAdicionarAluno;
        private System.Windows.Forms.Button btnAtualizarAluno;
        private System.Windows.Forms.Button btnExcluirAluno;
        private System.Windows.Forms.TextBox txtDia;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.Button btnAdicionarTreino;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblInstrutor = new System.Windows.Forms.Label();
            listAlunos = new System.Windows.Forms.ListView();
            txtId = new System.Windows.Forms.TextBox();
            txtNome = new System.Windows.Forms.TextBox();
            txtPeso = new System.Windows.Forms.TextBox();
            txtMeta = new System.Windows.Forms.TextBox();
            txtIMC = new System.Windows.Forms.TextBox();
            btnAdicionarAluno = new System.Windows.Forms.Button();
            btnAtualizarAluno = new System.Windows.Forms.Button();
            btnExcluirAluno = new System.Windows.Forms.Button();
            txtDia = new System.Windows.Forms.TextBox();
            txtDescricao = new System.Windows.Forms.TextBox();
            btnAdicionarTreino = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblInstrutor
            // 
            lblInstrutor.Anchor = System.Windows.Forms.AnchorStyles.None;
            lblInstrutor.AutoSize = true;
            lblInstrutor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblInstrutor.Location = new System.Drawing.Point(20, 20);
            lblInstrutor.Name = "lblInstrutor";
            lblInstrutor.Size = new System.Drawing.Size(36, 20);
            lblInstrutor.TabIndex = 0;
            lblInstrutor.Text = "Olá,";
            // 
            // listAlunos
            // 
            listAlunos.Anchor = System.Windows.Forms.AnchorStyles.None;
            listAlunos.Location = new System.Drawing.Point(20, 60);
            listAlunos.Name = "listAlunos";
            listAlunos.Size = new System.Drawing.Size(400, 200);
            listAlunos.TabIndex = 1;
            listAlunos.UseCompatibleStateImageBehavior = false;
            listAlunos.View = System.Windows.Forms.View.Details;
            listAlunos.SelectedIndexChanged += listAlunos_SelectedIndexChanged;
            // 
            // txtId
            // 
            txtId.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtId.Location = new System.Drawing.Point(440, 60);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "ID";
            txtId.Size = new System.Drawing.Size(100, 23);
            txtId.TabIndex = 2;
            // 
            // txtNome
            // 
            txtNome.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtNome.Location = new System.Drawing.Point(440, 90);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome";
            txtNome.Size = new System.Drawing.Size(100, 23);
            txtNome.TabIndex = 3;
            // 
            // txtPeso
            // 
            txtPeso.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtPeso.Location = new System.Drawing.Point(440, 120);
            txtPeso.Name = "txtPeso";
            txtPeso.PlaceholderText = "Peso Atual";
            txtPeso.Size = new System.Drawing.Size(100, 23);
            txtPeso.TabIndex = 4;
            // 
            // txtMeta
            // 
            txtMeta.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtMeta.Location = new System.Drawing.Point(440, 150);
            txtMeta.Name = "txtMeta";
            txtMeta.PlaceholderText = "Meta";
            txtMeta.Size = new System.Drawing.Size(100, 23);
            txtMeta.TabIndex = 5;
            // 
            // txtIMC
            // 
            txtIMC.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtIMC.Location = new System.Drawing.Point(440, 180);
            txtIMC.Name = "txtIMC";
            txtIMC.PlaceholderText = "IMC";
            txtIMC.Size = new System.Drawing.Size(100, 23);
            txtIMC.TabIndex = 6;
            // 
            // btnAdicionarAluno
            // 
            btnAdicionarAluno.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnAdicionarAluno.Location = new System.Drawing.Point(440, 210);
            btnAdicionarAluno.Name = "btnAdicionarAluno";
            btnAdicionarAluno.Size = new System.Drawing.Size(120, 30);
            btnAdicionarAluno.TabIndex = 7;
            btnAdicionarAluno.Text = "Adicionar";
            btnAdicionarAluno.Click += btnAdicionarAluno_Click;
            // 
            // btnAtualizarAluno
            // 
            btnAtualizarAluno.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnAtualizarAluno.Location = new System.Drawing.Point(570, 210);
            btnAtualizarAluno.Name = "btnAtualizarAluno";
            btnAtualizarAluno.Size = new System.Drawing.Size(120, 30);
            btnAtualizarAluno.TabIndex = 8;
            btnAtualizarAluno.Text = "Atualizar";
            btnAtualizarAluno.Click += btnAtualizarAluno_Click;
            // 
            // btnExcluirAluno
            // 
            btnExcluirAluno.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnExcluirAluno.Location = new System.Drawing.Point(440, 250);
            btnExcluirAluno.Name = "btnExcluirAluno";
            btnExcluirAluno.Size = new System.Drawing.Size(250, 30);
            btnExcluirAluno.TabIndex = 9;
            btnExcluirAluno.Text = "Excluir";
            btnExcluirAluno.Click += btnExcluirAluno_Click;
            // 
            // txtDia
            // 
            txtDia.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtDia.Location = new System.Drawing.Point(440, 300);
            txtDia.Name = "txtDia";
            txtDia.PlaceholderText = "Dia da semana";
            txtDia.Size = new System.Drawing.Size(100, 23);
            txtDia.TabIndex = 10;
            // 
            // txtDescricao
            // 
            txtDescricao.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtDescricao.Location = new System.Drawing.Point(440, 330);
            txtDescricao.Name = "txtDescricao";
            txtDescricao.PlaceholderText = "Descrição do treino";
            txtDescricao.Size = new System.Drawing.Size(100, 23);
            txtDescricao.TabIndex = 11;
            // 
            // btnAdicionarTreino
            // 
            btnAdicionarTreino.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnAdicionarTreino.Location = new System.Drawing.Point(440, 360);
            btnAdicionarTreino.Name = "btnAdicionarTreino";
            btnAdicionarTreino.Size = new System.Drawing.Size(250, 30);
            btnAdicionarTreino.TabIndex = 12;
            btnAdicionarTreino.Text = "Adicionar Treino";
            btnAdicionarTreino.Click += btnAdicionarTreino_Click;
            // 
            // FrmInstrutor
            // 
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_11_02_at_20_03_33;
            ClientSize = new System.Drawing.Size(720, 420);
            Controls.Add(lblInstrutor);
            Controls.Add(listAlunos);
            Controls.Add(txtId);
            Controls.Add(txtNome);
            Controls.Add(txtPeso);
            Controls.Add(txtMeta);
            Controls.Add(txtIMC);
            Controls.Add(btnAdicionarAluno);
            Controls.Add(btnAtualizarAluno);
            Controls.Add(btnExcluirAluno);
            Controls.Add(txtDia);
            Controls.Add(txtDescricao);
            Controls.Add(btnAdicionarTreino);
            Name = "FrmInstrutor";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Instrutor - Projetinho Maromba";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += FrmInstrutor_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
