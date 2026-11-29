using System.Drawing;
using System.Windows.Forms;
using LaundryBusinessLogic;
using LaundryDataLogic;

namespace LaundrySystem.WinForms
{
    public partial class frmAdminPanel : Form
    {
        private readonly LaundryService _service = new LaundryService(new LaundryRepository());
        private readonly DataGridView grid = new DataGridView();

        public frmAdminPanel()
        {
            InitializeComponent();
            Text = "Laundry Admin Panel";
            ClientSize = new Size(940, 560);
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

            var btnView = UiHelper.MakeButton("View Orders", 20, 480, 140, 45);
            var btnAccept = UiHelper.MakeButton("Accept Order", 170, 480, 140, 45, Color.SeaGreen);
            var btnDecline = UiHelper.MakeButton("Decline Order", 320, 480, 140, 45, Color.Firebrick);
            var btnReady = UiHelper.MakeButton("Mark Ready", 470, 480, 140, 45, Color.DarkOrange);
            var btnClaimed = UiHelper.MakeButton("Mark Claimed", 620, 480, 140, 45, Color.SteelBlue);
            var btnExit = UiHelper.MakeButton("Exit", 780, 480, 140, 45, Color.Gray);

            btnView.Click += (s, e) => LoadOrders();
            btnAccept.Click += (s, e) => DoAction(_service.AcceptOrder);
            btnDecline.Click += (s, e) => DoAction(_service.DeclineOrder);
            btnReady.Click += (s, e) => DoAction(_service.MarkReady);
            btnClaimed.Click += (s, e) => DoAction(_service.MarkClaimed);
            btnExit.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { btnView, btnAccept, btnDecline, btnReady, btnClaimed, btnExit });

            LoadOrders();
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
        }
    }
}