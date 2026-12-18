using System.Data;
using System.Drawing;
using System.Windows.Forms;
using LaundryBusinessLogic;

namespace LaundrySystem.WinForms
{
    public class frmReports : Form
    {
        private readonly ReportService _reports = new ReportService();
        private readonly DataGridView grid = new DataGridView();
        private readonly DateTimePicker dtFrom = new DateTimePicker();
        private readonly DateTimePicker dtTo = new DateTimePicker();
        private readonly Label lblToday = new Label();
        private readonly Label lblPending = new Label();

        public frmReports()
        {
            Text = "Reports";
            ClientSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            Controls.Add(UiHelper.MakeHeader("REPORTS & DASHBOARD", 70));

            lblToday.Location = new Point(20, 85);
            lblToday.AutoSize = true;
            lblToday.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblPending.Location = new Point(360, 85);
            lblPending.AutoSize = true;
            lblPending.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            Controls.Add(lblToday);
            Controls.Add(lblPending);

            Controls.Add(UiHelper.MakeLabel("From", 20, 128));
            dtFrom.SetBounds(65, 124, 130, 28);
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Value = DateTime.Today.AddDays(-30);
            Controls.Add(dtFrom);

            Controls.Add(UiHelper.MakeLabel("To", 210, 128));
            dtTo.SetBounds(235, 124, 130, 28);
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Value = DateTime.Today;
            Controls.Add(dtTo);

            var btnSales = UiHelper.MakeButton("Daily Sales", 400, 118, 140, 36);
            var btnPending = UiHelper.MakeButton("Pending Orders", 550, 118, 160, 36, Color.DarkOrange);
            var btnTop = UiHelper.MakeButton("Top Customers", 720, 118, 160, 36, Color.SeaGreen);
            btnSales.Click += (s, e) => LoadGrid(() => _reports.GetDailySales(dtFrom.Value, dtTo.Value));
            btnPending.Click += (s, e) => LoadGrid(() => _reports.GetPendingOrders());
            btnTop.Click += (s, e) => LoadGrid(() => _reports.GetTopCustomers());
            Controls.AddRange(new Control[] { btnSales, btnPending, btnTop });

            grid.SetBounds(20, 170, 860, 370);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.WhiteSmoke;
            grid.RowHeadersVisible = false;
            Controls.Add(grid);

            var btnClose = UiHelper.MakeButton("Close", 740, 550, 140, 35, Color.Gray);
            btnClose.Click += (s, e) => Close();
            Controls.Add(btnClose);

            Load += (s, e) =>
            {
                RefreshSummary();
                LoadGrid(() => _reports.GetDailySales(dtFrom.Value, dtTo.Value));
            };
        }

        private void RefreshSummary()
        {
            try
            {
                lblToday.Text = $"Today's Sales: ₱{_reports.GetTodaySales():N2}";
                lblPending.Text = $"Pending Orders: {_reports.GetPendingCount()}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load the dashboard.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrid(Func<DataTable> loader)
        {
            try
            {
                grid.DataSource = loader();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load the report.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
