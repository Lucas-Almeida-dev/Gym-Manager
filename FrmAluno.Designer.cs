namespace Projetinho_Maromba
{
    partial class FrmAluno
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.ListBox listTreinos;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.Label lblMeta;
        private System.Windows.Forms.Label lblIMC;
        private System.Windows.Forms.ProgressBar progressBarProgresso;
        private System.Windows.Forms.Button btnSair;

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
            lblNome = new System.Windows.Forms.Label();
            listTreinos = new System.Windows.Forms.ListBox();
            lblPeso = new System.Windows.Forms.Label();
            lblMeta = new System.Windows.Forms.Label();
            lblIMC = new System.Windows.Forms.Label();
            progressBarProgresso = new System.Windows.Forms.ProgressBar();
            btnSair = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.Anchor = System.Windows.Forms.AnchorStyles.None;
            lblNome.AutoSize = true;
            lblNome.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblNome.Location = new System.Drawing.Point(20, 20);
            lblNome.Name = "lblNome";
            lblNome.Size = new System.Drawing.Size(36, 20);
            lblNome.TabIndex = 0;
            lblNome.Text = "Olá,";
            // 
            // listTreinos
            // 
            listTreinos.Anchor = System.Windows.Forms.AnchorStyles.None;
            listTreinos.FormattingEnabled = true;
            listTreinos.ItemHeight = 15;
            listTreinos.Location = new System.Drawing.Point(20, 60);
            listTreinos.Name = "listTreinos";
            listTreinos.Size = new System.Drawing.Size(300, 154);
            listTreinos.TabIndex = 1;
            // 
            // lblPeso
            // 
            lblPeso.Anchor = System.Windows.Forms.AnchorStyles.None;
            lblPeso.AutoSize = true;
            lblPeso.Location = new System.Drawing.Point(340, 60);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new System.Drawing.Size(66, 15);
            lblPeso.TabIndex = 2;
            lblPeso.Text = "Peso Atual:";
            // 
            // lblMeta
            // 
            lblMeta.Anchor = System.Windows.Forms.AnchorStyles.None;
            lblMeta.AutoSize = true;
            lblMeta.Location = new System.Drawing.Point(340, 85);
            lblMeta.Name = "lblMeta";
            lblMeta.Size = new System.Drawing.Size(37, 15);
            lblMeta.TabIndex = 3;
            lblMeta.Text = "Meta:";
            // 
            // lblIMC
            // 
            lblIMC.Anchor = System.Windows.Forms.AnchorStyles.None;
            lblIMC.AutoSize = true;
            lblIMC.Location = new System.Drawing.Point(340, 110);
            lblIMC.Name = "lblIMC";
            lblIMC.Size = new System.Drawing.Size(32, 15);
            lblIMC.TabIndex = 4;
            lblIMC.Text = "IMC:";
            // 
            // progressBarProgresso
            // 
            progressBarProgresso.Anchor = System.Windows.Forms.AnchorStyles.None;
            progressBarProgresso.Location = new System.Drawing.Point(340, 140);
            progressBarProgresso.Name = "progressBarProgresso";
            progressBarProgresso.Size = new System.Drawing.Size(200, 23);
            progressBarProgresso.TabIndex = 5;
            // 
            // btnSair
            // 
            btnSair.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnSair.Location = new System.Drawing.Point(340, 180);
            btnSair.Name = "btnSair";
            btnSair.Size = new System.Drawing.Size(200, 30);
            btnSair.TabIndex = 6;
            btnSair.Text = "Sair";
            btnSair.Click += btnSair_Click;
            // 
            // FrmAluno
            // 
            ClientSize = new System.Drawing.Size(580, 240);
            Controls.Add(lblNome);
            Controls.Add(listTreinos);
            Controls.Add(lblPeso);
            Controls.Add(lblMeta);
            Controls.Add(lblIMC);
            Controls.Add(progressBarProgresso);
            Controls.Add(btnSair);
            Name = "FrmAluno";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Aluno - Projetinho Maromba";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += FrmAluno_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
