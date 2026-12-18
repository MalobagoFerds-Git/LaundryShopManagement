using System.Drawing;
using System.Windows.Forms;
using LaundryBusinessLogic;

namespace LaundrySystem.WinForms
{
    public partial class frmAdminPanel : Form
    {
        private readonly LaundryService _service = new LaundryService();
        private readonly DataGridView grid = new DataGridView();

        public frmAdminPanel()
        {
            InitializeComponent();
            Text = "Laundry Admin Panel";
            ClientSize = new Size(940, 610);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            Controls.Add(UiHelper.MakeHeader("LAUNDRY ADMIN PANEL", 70));

            grid.SetBounds(20, 90, 900, 370);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.WhiteSmoke;
            grid.RowHeadersVisible = false;
            Controls.Add(grid);

            // Row 1
            var btnView = UiHelper.MakeButton("View Orders", 20, 475, 215, 45);
            var btnAccept = UiHelper.MakeButton("Accept Order", 248, 475, 215, 45, Color.SeaGreen);
            var btnDecline = UiHelper.MakeButton("Decline Order", 476, 475, 215, 45, Color.Firebrick);
            var btnReady = UiHelper.MakeButton("Mark Ready", 704, 475, 215, 45, Color.DarkOrange);
            // Row 2
            var btnPay = UiHelper.MakeButton("Record Payment", 20, 535, 215, 45, Color.Teal);
            var btnClaimed = UiHelper.MakeButton("Mark Claimed", 248, 535, 215, 45, Color.SteelBlue);
            var btnReports = UiHelper.MakeButton("Reports", 476, 535, 215, 45, Color.SlateBlue);
            var btnExit = UiHelper.MakeButton("Exit", 704, 535, 215, 45, Color.Gray);

            btnView.Click += (s, e) => SafeLoadOrders();
            btnAccept.Click += (s, e) => DoAction(_service.AcceptOrder);
            btnDecline.Click += (s, e) => DoAction(_service.DeclineOrder);
            btnReady.Click += (s, e) => DoAction(_service.MarkReady);
            btnClaimed.Click += (s, e) => DoAction(_service.MarkClaimed);
            btnPay.Click += (s, e) => DoAction(id => { using var f = new frmPayment(id); f.ShowDialog(); });
            btnReports.Click += (s, e) => { using var f = new frmReports(); f.ShowDialog(); };
            btnExit.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                btnView, btnAccept, btnDecline, btnReady,
                btnPay, btnClaimed, btnReports, btnExit
            });

            SafeLoadOrders();
        }

        private void SafeLoadOrders()
        {
            try
            {
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load orders from the database.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrders()
        {
            grid.DataSource = _service.GetAllOrders().Select(o => new
            {
                o.Id,
                Customer = o.CustomerName,
                Contact = o.ContactNumber,
                Service = o.ServiceType,
                Kilos = o.Kilos,
                Total = o.TotalBill,
                Paid = o.AmountPaid,
                Balance = o.Balance,
                o.Status,
                Date = o.DateCreated.ToString("MMM dd, yyyy hh:mm tt")
            }).ToList();
        }

        private void DoAction(Action<int> action)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
            try
            {
                action(id);
                LoadOrders();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
