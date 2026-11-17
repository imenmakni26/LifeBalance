namespace LifeBalance
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.brandPanel = new LifeBalance.BrandPanel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.boxUserName = new LifeBalance.FieldBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.boxEmail = new LifeBalance.FieldBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.boxPassword = new LifeBalance.FieldBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnTogglePassword = new System.Windows.Forms.Button();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.boxConfirmPassword = new LifeBalance.FieldBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnToggleConfirmPassword = new System.Windows.Forms.Button();
            this.btnRegister = new LifeBalance.GradientButton();
            this.btnBackToLogin = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // brandPanel
            // 
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(400, 560);
            this.brandPanel.TabIndex = 0;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Location = new System.Drawing.Point(400, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(460, 560);
            this.pnlRight.TabIndex = 1;
            this.pnlRight.Controls.Add(this.btnBackToLogin);
            this.pnlRight.Controls.Add(this.btnRegister);
            this.pnlRight.Controls.Add(this.boxConfirmPassword);
            this.pnlRight.Controls.Add(this.lblConfirmPassword);
            this.pnlRight.Controls.Add(this.boxPassword);
            this.pnlRight.Controls.Add(this.lblPassword);
            this.pnlRight.Controls.Add(this.boxEmail);
            this.pnlRight.Controls.Add(this.lblEmail);
            this.pnlRight.Controls.Add(this.boxUserName);
            this.pnlRight.Controls.Add(this.lblUserName);
            this.pnlRight.Controls.Add(this.lblSubtitle);
            this.pnlRight.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(56, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Créer un compte";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(60, 82);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Rejoignez LifeBalance en quelques secondes";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblUserName.Location = new System.Drawing.Point(60, 134);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.TabIndex = 2;
            this.lblUserName.Text = "Nom d'utilisateur";
            // 
            // boxUserName
            // 
            this.boxUserName.Location = new System.Drawing.Point(60, 157);
            this.boxUserName.Name = "boxUserName";
            this.boxUserName.Size = new System.Drawing.Size(340, 44);
            this.boxUserName.TabIndex = 3;
            this.boxUserName.Controls.Add(this.txtUserName);
            // 
            // txtUserName
            // 
            this.txtUserName.BackColor = System.Drawing.Color.White;
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUserName.Location = new System.Drawing.Point(14, 12);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(312, 20);
            this.txtUserName.TabIndex = 0;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblEmail.Location = new System.Drawing.Point(60, 198);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email";
            // 
            // boxEmail
            // 
            this.boxEmail.Location = new System.Drawing.Point(60, 221);
            this.boxEmail.Name = "boxEmail";
            this.boxEmail.Size = new System.Drawing.Size(340, 44);
            this.boxEmail.TabIndex = 5;
            this.boxEmail.Controls.Add(this.txtEmail);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmail.Location = new System.Drawing.Point(14, 12);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(312, 20);
            this.txtEmail.TabIndex = 0;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPassword.Location = new System.Drawing.Point(60, 262);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 6;
            this.lblPassword.Text = "Mot de passe (8 car. min)";
            // 
            // boxPassword
            // 
            this.boxPassword.Location = new System.Drawing.Point(60, 285);
            this.boxPassword.Name = "boxPassword";
            this.boxPassword.Size = new System.Drawing.Size(340, 44);
            this.boxPassword.TabIndex = 7;
            this.boxPassword.Controls.Add(this.btnTogglePassword);
            this.boxPassword.Controls.Add(this.txtPassword);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.Location = new System.Drawing.Point(14, 12);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(272, 20);
            this.txtPassword.TabIndex = 0;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnTogglePassword
            // 
            this.btnTogglePassword.BackColor = System.Drawing.Color.White;
            this.btnTogglePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTogglePassword.FlatAppearance.BorderSize = 0;
            this.btnTogglePassword.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTogglePassword.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnTogglePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTogglePassword.Font = new System.Drawing.Font("Segoe UI Emoji", 10F);
            this.btnTogglePassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTogglePassword.Location = new System.Drawing.Point(296, 7);
            this.btnTogglePassword.Name = "btnTogglePassword";
            this.btnTogglePassword.Size = new System.Drawing.Size(36, 30);
            this.btnTogglePassword.TabIndex = 1;
            this.btnTogglePassword.TabStop = false;
            this.btnTogglePassword.Text = "👁";
            this.btnTogglePassword.UseVisualStyleBackColor = false;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblConfirmPassword.Location = new System.Drawing.Point(60, 326);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.TabIndex = 8;
            this.lblConfirmPassword.Text = "Confirmer le mot de passe";
            // 
            // boxConfirmPassword
            // 
            this.boxConfirmPassword.Location = new System.Drawing.Point(60, 349);
            this.boxConfirmPassword.Name = "boxConfirmPassword";
            this.boxConfirmPassword.Size = new System.Drawing.Size(340, 44);
            this.boxConfirmPassword.TabIndex = 9;
            this.boxConfirmPassword.Controls.Add(this.btnToggleConfirmPassword);
            this.boxConfirmPassword.Controls.Add(this.txtConfirmPassword);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.White;
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(14, 12);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(272, 20);
            this.txtConfirmPassword.TabIndex = 0;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnToggleConfirmPassword
            // 
            this.btnToggleConfirmPassword.BackColor = System.Drawing.Color.White;
            this.btnToggleConfirmPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleConfirmPassword.FlatAppearance.BorderSize = 0;
            this.btnToggleConfirmPassword.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnToggleConfirmPassword.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnToggleConfirmPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleConfirmPassword.Font = new System.Drawing.Font("Segoe UI Emoji", 10F);
            this.btnToggleConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnToggleConfirmPassword.Location = new System.Drawing.Point(296, 7);
            this.btnToggleConfirmPassword.Name = "btnToggleConfirmPassword";
            this.btnToggleConfirmPassword.Size = new System.Drawing.Size(36, 30);
            this.btnToggleConfirmPassword.TabIndex = 1;
            this.btnToggleConfirmPassword.TabStop = false;
            this.btnToggleConfirmPassword.Text = "👁";
            this.btnToggleConfirmPassword.UseVisualStyleBackColor = false;
            // 
            // btnRegister
            // 
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegister.Location = new System.Drawing.Point(60, 422);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(340, 48);
            this.btnRegister.TabIndex = 10;
            this.btnRegister.Text = "S'inscrire";
            // 
            // btnBackToLogin
            // 
            this.btnBackToLogin.BackColor = System.Drawing.Color.White;
            this.btnBackToLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToLogin.FlatAppearance.BorderSize = 0;
            this.btnBackToLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.btnBackToLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.btnBackToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnBackToLogin.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnBackToLogin.Location = new System.Drawing.Point(60, 484);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new System.Drawing.Size(340, 38);
            this.btnBackToLogin.TabIndex = 11;
            this.btnBackToLogin.Text = "Déjà un compte ? Se connecter";
            this.btnBackToLogin.UseVisualStyleBackColor = false;
            // 
            // RegisterForm
            // 
            this.AcceptButton = this.btnRegister;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(860, 560);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.brandPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LifeBalance - Inscription";
            this.ResumeLayout(false);
        }

        #endregion

        private LifeBalance.BrandPanel brandPanel;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUserName;
        private LifeBalance.FieldBox boxUserName;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label lblEmail;
        private LifeBalance.FieldBox boxEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private LifeBalance.FieldBox boxPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnTogglePassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private LifeBalance.FieldBox boxConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnToggleConfirmPassword;
        private LifeBalance.GradientButton btnRegister;
        private System.Windows.Forms.Button btnBackToLogin;
    }
}