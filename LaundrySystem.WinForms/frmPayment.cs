using System.Drawing;
using System.Windows.Forms;
using LaundryBusinessLogic;

namespace LaundrySystem.WinForms
{
    public class frmPayment : Form
    {
        private readonly LaundryService _service = new LaundryService();
        private readonly int _orderId;
        private readonly Label lblInfo = new Label();
        private readonly TextBox txtAmount = new TextBox();

        public frmPayment(int orderId)
        {
            _orderId = orderId;
            Text = "Record Payment";
            ClientSize = new Size(460, 390);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            Controls.Add(UiHelper.MakeHeader("RECORD PAYMENT", 70));

            lblInfo.SetBounds(40, 90, 380, 150);
            lblInfo.Font = new Font("Segoe UI", 11);
            Controls.Add(lblInfo);

            Controls.Add(UiHelper.MakeLabel("Amount received (₱)", 40, 250));
            txtAmount.SetBounds(40, 275, 380, 28);
            Controls.Add(txtAmount);

            var btnPay = UiHelper.MakeButton("Pay", 40, 325, 170, 40);
            var btnClose = UiHelper.MakeButton("Close", 250, 325, 170, 40, Color.Gray);
            btnPay.Click += BtnPay_Click;
            btnClose.Click += (s, e) => Close();
            Controls.Add(btnPay);
            Controls.Add(btnClose);
            AcceptButton = btnPay;

            Load += (s, e) => RefreshInfo();
        }

        private void RefreshInfo()
        {
            try
            {
                var o = _service.GetOrder(_orderId);
                lblInfo.Text =
                    $"Order #{o.Id}   ({o.Status})\n" +
                    $"Customer: {o.CustomerName}\n" +
                    $"Service: {o.ServiceType}  ({o.Kilos:N1} kg)\n" +
                    $"Total: ₱{o.TotalBill:N2}\n" +
                    $"Paid so far: ₱{o.AmountPaid:N2}\n" +
                    $"Balance: ₱{o.Balance:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid amount.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal change = _service.RecordPayment(_orderId, amount);
                string receipt = _service.BuildReceipt(_orderId);
                MessageBox.Show($"{receipt}\nAmount received: ₱{amount:N2}\nChange: ₱{change:N2}",
                    "Payment Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAmount.Clear();
                RefreshInfo();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot Record Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the payment.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
