using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankTeller.TellerApp
{
    public class Form1 : Form
    {
        private readonly ApiService _api = new();
        private Button btnCallNext;
        private Label lblCurrentNumber;
        private GroupBox gbTransfer;
        private TextBox txtFrom, txtTo;
        private NumericUpDown nudAmount;
        private Button btnTransfer;
        private GroupBox gbRates;
        private DataGridView dgvRates;
        private Button btnUpdateRates;
        private RichTextBox rtbLog;

        public Form1()
        {
            SetupUI();
            this.Load += async (s, e) => await LoadRates();
        }

        private void SetupUI()
        {
            this.Text = "Теллерийн апп";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            btnCallNext = new Button
            {
                Text = "Дараагийн үйлчлүүлэгчийг дуудах",
                Location = new Point(20, 20),
                Size = new Size(220, 40),
                BackColor = Color.Blue
            };
            btnCallNext.Click += async (s, e) => await CallNextAsync();

            lblCurrentNumber = new Label
            {
                Text = "Дуудагдсан дугаар: ---",
                Location = new Point(260, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Red
            };

            gbTransfer = new GroupBox { Text = "Мөнгө шилжүүлэх", Location = new Point(20, 80), Size = new Size(350, 150) };
            var lblFrom = new Label { Text = "Данснаас:", Location = new Point(10, 30), AutoSize = true };
            txtFrom = new TextBox { Location = new Point(100, 27), Width = 150 };
            var lblTo = new Label { Text = "Дансруу:", Location = new Point(10, 60), AutoSize = true };
            txtTo = new TextBox { Location = new Point(100, 57), Width = 150 };
            var lblAmount = new Label { Text = "Дүн:", Location = new Point(10, 90), AutoSize = true };
            nudAmount = new NumericUpDown { Location = new Point(100, 87), Width = 150, DecimalPlaces = 2, Minimum = 0, Maximum = 10000000 };
            btnTransfer = new Button { Text = "Шилжүүлэх", Location = new Point(260, 85), Size = new Size(80, 30), BackColor = Color.LightGoldenrodYellow };
            btnTransfer.Click += async (s, e) => await TransferAsync();

            gbTransfer.Controls.AddRange(new Control[] { lblFrom, txtFrom, lblTo, txtTo, lblAmount, nudAmount, btnTransfer });

            gbRates = new GroupBox { Text = "Валютын ханш", Location = new Point(400, 20), Size = new Size(360, 250) };
            dgvRates = new DataGridView
            {
                Location = new Point(10, 30),
                Size = new Size(340, 170),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvRates.Columns.Add("Currency", "Валют");
            dgvRates.Columns.Add("Rate", "Ханш (₮)");

            btnUpdateRates = new Button { Text = "Ханш өөрчлөх", Location = new Point(10, 210), Size = new Size(120, 30), BackColor = Color.Green };
            btnUpdateRates.Click += async (s, e) => await UpdateRatesAsync();

            gbRates.Controls.AddRange(new Control[] { dgvRates, btnUpdateRates });

            rtbLog = new RichTextBox { Location = new Point(20, 250), Size = new Size(740, 280), ReadOnly = true, Font = new Font("Consolas", 9) };

            this.Controls.AddRange(new Control[] { btnCallNext, lblCurrentNumber, gbTransfer, gbRates, rtbLog });
        }

        private async Task CallNextAsync()
        {
            var number = await _api.CallNextAsync();
            if (number.HasValue)
            {
                lblCurrentNumber.Text = $"Дуудагдсан дугаар: {number}";
                Log($"Дугаар {number} дуудагдлаа.");
            }
            else
                MessageBox.Show("Дараалалд үйлчлүүлэгч байхгүй.");
        }

        private async Task TransferAsync()
        {
            if (string.IsNullOrWhiteSpace(txtFrom.Text) || string.IsNullOrWhiteSpace(txtTo.Text))
            {
                MessageBox.Show("Дансны дугаар оруулна уу.");
                return;
            }
            bool success = await _api.TransferAsync(txtFrom.Text, txtTo.Text, nudAmount.Value);
            if (success)
            {
                Log($"{nudAmount.Value:C} - {txtFrom.Text} -> {txtTo.Text} шилжүүлэгдлээ.");
                MessageBox.Show("Амжилттай шилжүүлэгдлээ.");
            }
            else
                MessageBox.Show("Алдаа: Дансны дугаар эсвэл хүрэлцэхгүй дүн.");
        }

        private async Task UpdateRatesAsync()
        {
            var newRates = new Dictionary<string, decimal> { { "USD", 3500m }, { "EUR", 3800m }, { "RUB", 40m } };
            await _api.UpdateRatesAsync(newRates);
            Log("Валютын ханш шинэчлэгдлээ.");
            await LoadRates();
        }

        private async Task LoadRates()
        {
            var rates = await _api.GetRatesAsync();
            dgvRates.Rows.Clear();
            foreach (var rate in rates)
                dgvRates.Rows.Add(rate.Key, rate.Value);
        }

        private void Log(string msg) => rtbLog.AppendText($"{DateTime.Now:HH:mm:ss} - {msg}{Environment.NewLine}");
    }
}