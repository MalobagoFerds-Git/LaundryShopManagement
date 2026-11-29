using System.Drawing;
using System.Windows.Forms;

namespace LaundrySystem.WinForms
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
            Text = "Laundry Shop Management System";
            ClientSize = new Size(700, 420);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 248, 255);

            Controls.Add(UiHelper.MakeHeader("LAUNDRY SHOP MANAGEMENT SYSTEM", 140, 20));

            var btnCustomer = UiHelper.MakeButton("Customer Order", 150, 220, 190, 55);
            var btnAdmin = UiHelper.MakeButton("Admin Login", 360, 220, 190, 55);
            var btnExit = UiHelper.MakeButton("Exit", 255, 300, 190, 55, Color.Gray);

            btnCustomer.Click += (s, e) => { using var f = new CustomerOrderForm(); f.ShowDialog(); };
            btnAdmin.Click += (s, e) => { using var f = new frmAdminLogin(); f.ShowDialog(); };
            btnExit.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { btnCustomer, btnAdmin, btnExit });
        }
    }
}