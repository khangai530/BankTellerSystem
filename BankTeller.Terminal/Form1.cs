using System;
using System.Drawing;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;

namespace BankTeller.Terminal
{
    public class    Form1 : Form
    {
        private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:7080/") };
        private Button btnGetNumber;
        private Label lblNumber;
        private TextBox txtLog;

        public Form1()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Дугаар олгох терминал";
            this.Size = new Size(450, 320);
            this.StartPosition = FormStartPosition.CenterScreen;

            btnGetNumber = new Button
            {
                Text = "Дугаар авах",
                Location = new Point(50, 40),
                Size = new Size(120, 35),
                BackColor = Color.LightGreen
            };
            btnGetNumber.Click += async (s, e) => await GetNumberAsync();

            lblNumber = new Label
            {
                Text = "Таны дугаар: ",
                Location = new Point(50, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            txtLog = new TextBox
            {
                Location = new Point(50, 140),
                Size = new Size(340, 120),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical
            };

            this.Controls.Add(btnGetNumber);
            this.Controls.Add(lblNumber);
            this.Controls.Add(txtLog);
        }

        private async Task GetNumberAsync()
        {
            try
            {
                var response = await _http.PostAsync("api/Queue/getNumber", null);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<NumberResponse>(json, options);
                lblNumber.Text = $"Таны дугаар: {result?.Number}";
                txtLog.AppendText($"{DateTime.Now:HH:mm:ss} - Дугаар {result?.Number} авлаа{Environment.NewLine}");
                MessageBox.Show($"Дугаар {result?.Number} хэвлэгдлээ.", "Амжилттай");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Алдаа: {ex.Message}");
                txtLog.AppendText($"{DateTime.Now:HH:mm:ss} - Алдаа: {ex.Message}{Environment.NewLine}");
            }
        }
    }

    public class NumberResponse
    {
        public int Number { get; set; }
    }
}