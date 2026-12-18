using System.Drawing;
using System.Windows.Forms;
using LaundryBusinessLogic;

namespace LaundrySystem.WinForms
{
    public partial class frmAdminLogin : Form
    {
        private readonly AuthenticationService _auth = new AuthenticationService();
        private readonly TextBox txtUser = new TextBox();
        private readonly TextBox txtPass = new TextBox();

        public frmAdminLogin()
        {
            InitializeComponent();
            Text = "Admin Login";
            ClientSize = new Size(380, 310);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            Controls.Add(UiHelper.MakeHeader("ADMIN LOGIN", 70));

            Controls.Add(UiHelper.MakeLabel("Username", 40, 95));
            txtUser.SetBounds(40, 120, 300, 28);
            Controls.Add(txtUser);

            Controls.Add(UiHelper.MakeLabel("Password", 40, 160));
            txtPass.SetBounds(40, 185, 300, 28);
            txtPass.UseSystemPasswordChar = true;
            Controls.Add(txtPass);

            var btnLogin = UiHelper.MakeButton("Login", 40, 235, 140, 40);
            var btnCancel = UiHelper.MakeButton("Cancel", 200, 235, 140, 40, Color.Gray);
            btnLogin.Click += BtnLogin_Click;
            btnCancel.Click += (s, e) => Close();
            Controls.Add(btnLogin);
            Controls.Add(btnCancel);

            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            bool ok;
            try
            {
                ok = _auth.LoginAdmin(txtUser.Text.Trim(), txtPass.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot reach the database.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ok)
            {
                Hide();
                using (var panel = new frmAdminPanel())
                {
                    panel.ShowDialog();
                }
                Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Clear();
                txtPass.Focus();
            }
        }
    }
}
