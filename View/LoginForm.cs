using System;
using System.Windows.Forms;
using Controller.Services;

namespace LifeBalance
{
    public partial class LoginForm : Form
    {
        private readonly AuthController _authController;

        public LoginForm()
        {
            InitializeComponent();
            _authController = new AuthController();
            btnLogin.Click += btnLogin_Click;
            btnOpenRegister.Click += btnOpenRegister_Click;
            btnTogglePassword.Click += btnTogglePassword_Click;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            btnLogin.Text = "Connexion en cours...";

            try
            {
                var result = await _authController.LoginAsync(txtEmail.Text, txtPassword.Text);

                if (result.Success)
                {
                    var dashboard = new Form1();
                    dashboard.FormClosed += (s, args) => this.Close();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show(result.Message, "Échec de connexion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de connexion : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Se connecter";
            }
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnTogglePassword.Text = txtPassword.UseSystemPasswordChar ? "👁" : "🙈";
        }

        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            using (var registerForm = new RegisterForm())
            {
                this.Hide();
                registerForm.ShowDialog();
                this.Show();
            }
        }
    }
}