using System.Drawing;
using System.Windows.Forms;
using LaundryBusinessLogic;

namespace LaundrySystem.WinForms
{
    public partial class CustomerOrderForm : Form
    {
        private readonly LaundryService _service = new LaundryService();
        private readonly TextBox txtName = new TextBox();
        private readonly TextBox txtContact = new TextBox();
        private readonly ComboBox cboService = new ComboBox();
        private readonly NumericUpDown numKilos = new NumericUpDown();
        private readonly Label lblTotal = new Label();

        public CustomerOrderForm()
        {
            InitializeComponent();
            Text = "Customer Order";
            ClientSize = new Size(480, 480);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            Controls.Add(UiHelper.MakeHeader("PLACE LAUNDRY ORDER", 70));

            Controls.Add(UiHelper.MakeLabel("Customer Name", 60, 100));
            txtName.SetBounds(60, 125, 360, 28);
            Controls.Add(txtName);

            Controls.Add(UiHelper.MakeLabel("Contact Number", 60, 165));
            txtContact.SetBounds(60, 190, 360, 28);
            Controls.Add(txtContact);

            Controls.Add(UiHelper.MakeLabel("Service", 60, 230));
            cboService.SetBounds(60, 255, 360, 28);
            cboService.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadServices();
            cboService.SelectedIndexChanged += (s, e) => UpdateTotal();
            Controls.Add(cboService);

            Controls.Add(UiHelper.MakeLabel("Kilos", 60, 295));
            numKilos.SetBounds(60, 320, 150, 28);
            numKilos.DecimalPlaces = 1;
            numKilos.Increment = 0.5m;
            numKilos.Minimum = 0;
            numKilos.Maximum = 100;
            numKilos.ValueChanged += (s, e) => UpdateTotal();
            Controls.Add(numKilos);

            lblTotal.Location = new Point(60, 365);
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTotal.Text = "Total Bill: ₱0.00";
            Controls.Add(lblTotal);

            var btnPlace = UiHelper.MakeButton("Place Order", 60, 415, 170, 40);
            var btnBack = UiHelper.MakeButton("Back", 250, 415, 170, 40, Color.Gray);
            btnPlace.Click += BtnPlace_Click;
            btnBack.Click += (s, e) => Close();
            Controls.Add(btnPlace);
            Controls.Add(btnBack);
        }

        private void LoadServices()
        {
            try
            {
                foreach (var name in _service.GetServices().Keys)
                    cboService.Items.Add(name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load services from the database.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTotal()
        {
            if (cboService.SelectedItem == null)
            {
                lblTotal.Text = "Total Bill: ₱0.00";
                return;
            }
            decimal total = _service.ComputeBill(cboService.SelectedItem.ToString()!, numKilos.Value);
            lblTotal.Text = $"Total Bill: ₱{total:N2}";
        }

        private void BtnPlace_Click(object? sender, EventArgs e)
        {
            try
            {
                string service = cboService.SelectedItem?.ToString() ?? "";
                var order = _service.PlaceOrder(txtName.Text, txtContact.Text, service, numKilos.Value);

                MessageBox.Show(
                    $"Order #{order.Id} placed!\nTotal Bill: ₱{order.TotalBill:N2}\nStatus: {order.Status}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtName.Clear();
                txtContact.Clear();
                cboService.SelectedIndex = -1;
                numKilos.Value = 0;
                UpdateTotal();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the order.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}