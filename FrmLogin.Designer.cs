namespace Projetinho_Maromba
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Button btnEntrar;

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
            txtEmail = new System.Windows.Forms.TextBox();
            txtSenha = new System.Windows.Forms.TextBox();
            btnEntrar = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // txtEmail
            // 
            txtEmail.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtEmail.Location = new System.Drawing.Point(375, 187);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new System.Drawing.Size(240, 23);
            txtEmail.TabIndex = 0;
            txtEmail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtSenha
            // 
            txtSenha.Anchor = System.Windows.Forms.AnchorStyles.None;
            txtSenha.Location = new System.Drawing.Point(375, 227);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Senha";
            txtSenha.Size = new System.Drawing.Size(240, 23);
            txtSenha.TabIndex = 1;
            txtSenha.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // btnEntrar
            // 
            btnEntrar.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnEntrar.AutoSize = true;
            btnEntrar.Location = new System.Drawing.Point(375, 267);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new System.Drawing.Size(240, 30);
            btnEntrar.TabIndex = 2;
            btnEntrar.Text = "Entrar";
            btnEntrar.Click += btnEntrar_Click;
            // 
            // FrmLogin
            // 
            BackgroundImage = Properties.Resources.background_de_academia;
            ClientSize = new System.Drawing.Size(1077, 578);
            Controls.Add(txtEmail);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenha);
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Login - Projetinho Maromba";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            FormClosing += FrmLogin_FormClosing;
            Load += FrmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
