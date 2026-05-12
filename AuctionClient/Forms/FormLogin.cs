using System;
using System.Windows.Forms;
using AuctionClient.Network;
using AuctionClient.Utils;

namespace AuctionClient.Forms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            
            // Đăng ký sự kiện từ TcpClientManager
            TcpClientManager.Instance.OnLoginResponse += Instance_OnLoginResponse;
            TcpClientManager.Instance.OnRegisterResponse += Instance_OnRegisterResponse;
            TcpClientManager.Instance.OnErrorMessage += Instance_OnErrorMessage;
            
            Console.WriteLine("[DEBUG] FormLogin đã khởi tạo và đăng ký sự kiện.");
        }

        private void Instance_OnRegisterResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnRegisterResponse(parts))); return; }
            
            btnRegister.Enabled = true;
            if (parts[1] == "SUCCESS")
            {
                MessageBox.Show("Đăng ký thành công! Hãy đăng nhập.", "Thông báo");
                txtRegFullName.Clear();
                txtRegPhone.Clear();
                txtRegUsername.Clear();
                txtRegPassword.Clear();
            }
            else
            {
                MessageBox.Show($"Đăng ký thất bại: {parts[2]}", "Lỗi");
            }
        }

        private void Instance_OnErrorMessage(string error)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => Instance_OnErrorMessage(error)));
                return;
            }
            
            // Bật lại nút bấm nếu có lỗi
            btnLogin.Enabled = true;
            btnRegister.Enabled = true;
            btnLogin.Text = "Kết nối & Đăng nhập";
            
            MessageBox.Show(error, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Console.WriteLine($"[ERROR] {error}");
        }

        private void Instance_OnLoginResponse(string[] parts)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => Instance_OnLoginResponse(parts)));
                return;
            }

            btnLogin.Enabled = true;
            btnLogin.Text = "Kết nối & Đăng nhập";

            if (parts.Length >= 2 && parts[1] == "SUCCESS")
            {
                Console.WriteLine("[DEBUG] Đăng nhập thành công!");
                string fullName = parts.Length >= 4 ? parts[3] : "Người dùng";
                string phone = parts.Length >= 5 ? parts[4] : "";
                
                FormDashboard dashboard = new FormDashboard(fullName, phone);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                string msg = parts.Length >= 3 ? parts[2] : "Đăng nhập thất bại.";
                MessageBox.Show(msg, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Console.WriteLine($"[LOGIN FAIL] {msg}");
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            Console.WriteLine("[DEBUG] Bạn vừa click nút Đăng nhập.");
            
            string username = txtLoginUsername.Text.Trim();
            string password = txtLoginPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo");
                return;
            }

            // Thay đổi trạng thái UI
            btnLogin.Enabled = false;
            btnLogin.Text = "Đang kết nối...";

            try 
            {
                Console.WriteLine("[DEBUG] Đang thử kết nối tới Server 127.0.0.1:8888...");
                bool connected = await TcpClientManager.Instance.ConnectToServer("127.0.0.1", 8888);
                
                if (connected)
                {
                    Console.WriteLine("[DEBUG] Kết nối thành công. Đang gửi lệnh LOGIN...");
                    await TcpClientManager.Instance.SendLogin(username, password);
                }
                else 
                {
                    // Lỗi đã được xử lý bởi Instance_OnErrorMessage
                    Console.WriteLine("[DEBUG] Kết nối thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi phát sinh: {ex.Message}");
                btnLogin.Enabled = true;
                btnLogin.Text = "Kết nối & Đăng nhập";
            }
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtRegFullName.Text.Trim();
            string phone = txtRegPhone.Text.Trim();
            string username = txtRegUsername.Text.Trim();
            string password = txtRegPassword.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone) || 
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng điền đủ thông tin đăng ký!");
                return;
            }

            btnRegister.Enabled = false;

            bool connected = await TcpClientManager.Instance.ConnectToServer("127.0.0.1", 8888);
            if (connected)
            {
                await TcpClientManager.Instance.SendRegister(username, password, fullName, phone);
            }
            
            btnRegister.Enabled = true;
        }

        private void txtRegPassword_TextChanged(object sender, EventArgs e) { }
    }
}
