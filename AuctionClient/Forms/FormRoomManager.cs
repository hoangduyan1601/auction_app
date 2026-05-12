using System;
using System.Drawing;
using System.Windows.Forms;
using AuctionClient.Network;
using AuctionClient.Utils;

namespace AuctionClient.Forms
{
    public partial class FormRoomManager : Form
    {
        private int _activeRoomId = -1;
        
        // --- CÁC CONTROL PHẢI LÀ BIẾN LỚP (MEMBER VARIABLES) ---
        private GroupBox gbRoomInfo;
        private GroupBox gbAddItem;
        
        private TextBox txtRoomName;
        private DateTimePicker dtpStartTime;
        private Button btnCreateRoom;

        private TextBox txtItemName;
        private TextBox txtItemDesc;
        private TextBox txtItemImage;
        private TextBox txtStartPrice;
        private TextBox txtBuyNowPrice;
        private Button btnAddItem;

        private DataGridView dgvItemQueue;
        private Button btnFinish;

        public FormRoomManager()
        {
            SetupRoomManagerUI();
            
            // Đăng ký sự kiện mạng
            TcpClientManager.Instance.OnCreateRoomResponse += Instance_OnCreateRoomResponse;
            TcpClientManager.Instance.OnAddItemResponse += Instance_OnAddItemResponse;
            TcpClientManager.Instance.OnErrorMessage += Instance_OnErrorMessage;
        }

        private void Instance_OnErrorMessage(string error)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnErrorMessage(error))); return; }
            MessageBox.Show(error, "Lỗi từ Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Instance_OnCreateRoomResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnCreateRoomResponse(parts))); return; }

            if (parts[1] == "SUCCESS")
            {
                _activeRoomId = int.Parse(parts[2]);
                MessageBox.Show($"Khởi tạo phòng thành công! ID: {_activeRoomId}\nBây giờ hãy thêm vật phẩm vào hàng đợi.", "Thông báo");
                
                txtRoomName.Enabled = false;
                dtpStartTime.Enabled = false;
                btnCreateRoom.Enabled = false;
                gbAddItem.Enabled = true;
            }
            else
            {
                MessageBox.Show("Khởi tạo phòng thất bại!", "Lỗi");
            }
        }

        private void Instance_OnAddItemResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnAddItemResponse(parts))); return; }

            if (parts[1] == "SUCCESS")
            {
                MessageBox.Show("Thêm vật phẩm thành công!", "Thông báo");
                dgvItemQueue.Rows.Add(dgvItemQueue.Rows.Count + 1, txtItemName.Text, txtStartPrice.Text, txtBuyNowPrice.Text);
                
                txtItemName.Clear();
                txtItemDesc.Clear();
                txtStartPrice.Clear();
                txtBuyNowPrice.Clear();
            }
        }

        private void SetupRoomManagerUI()
        {
            this.Text = "Quản lý: Tạo phòng & Đăng bán vật phẩm";
            this.Size = new Size(650, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblTitle = new Label { Text = "QUẢN LÝ: TẠO PHÒNG & ĐĂNG BÁN VẬT PHẨM", Font = new Font("Arial", 12, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };
            this.Controls.Add(lblTitle);

            // 1. THÔNG TIN PHÒNG
            gbRoomInfo = new GroupBox { Text = "1. Thông tin Phòng (Room)", Location = new Point(20, 50), Size = new Size(590, 140) };
            this.Controls.Add(gbRoomInfo);

            Label lblRoomName = new Label { Text = "Tên phòng:", Location = new Point(20, 35), AutoSize = true };
            txtRoomName = new TextBox { Location = new Point(220, 32), Width = 340, Text = "Thanh lý đồ điện tử" };

            Label lblStartTime = new Label { Text = "Thời gian bắt đầu (StartTime):", Location = new Point(20, 75), AutoSize = true };
            dtpStartTime = new DateTimePicker { Location = new Point(220, 72), Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm:ss" };

            btnCreateRoom = new Button { Text = "Khởi tạo Phòng", Location = new Point(220, 105), Size = new Size(150, 30), Cursor = Cursors.Hand, BackColor = Color.LightBlue };
            btnCreateRoom.Click += async (s, e) => {
                string name = txtRoomName.Text.Trim();
                DateTime time = dtpStartTime.Value;
                if (string.IsNullOrEmpty(name)) { MessageBox.Show("Vui lòng nhập tên phòng!"); return; }
                await TcpClientManager.Instance.SendCreateRoom(name, time);
            };

            gbRoomInfo.Controls.AddRange(new Control[] { lblRoomName, txtRoomName, lblStartTime, dtpStartTime, btnCreateRoom });

            // 2. THÊM VẬT PHẨM
            gbAddItem = new GroupBox { Text = "2. Thêm Vật phẩm vào Hàng đợi (Queue)", Location = new Point(20, 200), Size = new Size(590, 250), Enabled = false };
            this.Controls.Add(gbAddItem);

            int startY = 30; int gapY = 35;
            Label lblItemName = new Label { Text = "Tên vật phẩm:", Location = new Point(20, startY), AutoSize = true };
            txtItemName = new TextBox { Location = new Point(220, startY - 3), Width = 340 };

            Label lblItemDesc = new Label { Text = "Mô tả (Description):", Location = new Point(20, startY + gapY), AutoSize = true };
            txtItemDesc = new TextBox { Location = new Point(220, startY + gapY - 3), Width = 340 };

            Label lblItemImg = new Label { Text = "Hình ảnh (ImageUrl):", Location = new Point(20, startY + gapY * 2), AutoSize = true };
            txtItemImage = new TextBox { Location = new Point(220, startY + gapY * 2 - 3), Width = 340, Text = "default.jpg" };

            Label lblStartPrice = new Label { Text = "Giá khởi điểm (VNĐ):", Location = new Point(20, startY + gapY * 3), AutoSize = true };
            txtStartPrice = new TextBox { Location = new Point(220, startY + gapY * 3 - 3), Width = 150, Text = "0" };

            Label lblBuyNow = new Label { Text = "Giá Mua Ngay (BuyNowPrice):", Location = new Point(20, startY + gapY * 4), AutoSize = true };
            txtBuyNowPrice = new TextBox { Location = new Point(220, startY + gapY * 4 - 3), Width = 150 };

            btnAddItem = new Button { Text = "+ Thêm vào hàng đợi", Location = new Point(220, startY + gapY * 5), Size = new Size(150, 30), Cursor = Cursors.Hand };
            btnAddItem.Click += async (s, e) => {
                if (_activeRoomId == -1) return;
                decimal? buyNow = string.IsNullOrEmpty(txtBuyNowPrice.Text) ? null : (decimal?)decimal.Parse(txtBuyNowPrice.Text);
                await TcpClientManager.Instance.SendAddItem(_activeRoomId, txtItemName.Text, txtItemDesc.Text, txtItemImage.Text, decimal.Parse(txtStartPrice.Text), buyNow);
            };

            gbAddItem.Controls.AddRange(new Control[] { lblItemName, txtItemName, lblItemDesc, txtItemDesc, lblItemImg, txtItemImage, lblStartPrice, txtStartPrice, lblBuyNow, txtBuyNowPrice, btnAddItem });

            // 3. DANH SÁCH
            dgvItemQueue = new DataGridView
            {
                Location = new Point(20, 465),
                Size = new Size(590, 185),
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            dgvItemQueue.Columns.Add("colOrder", "STT");
            dgvItemQueue.Columns.Add("colName", "Tên Vật Phẩm");
            dgvItemQueue.Columns.Add("colPrice", "Giá Khởi Điểm");
            dgvItemQueue.Columns.Add("colBuyNow", "Giá Mua Ngay");
            this.Controls.Add(dgvItemQueue);

            btnFinish = new Button { Text = "XONG", Location = new Point(20, 665), Size = new Size(120, 40), Font = new Font("Arial", 10, FontStyle.Bold), Cursor = Cursors.Hand, BackColor = Color.LightGreen };
            btnFinish.Click += (s, e) => this.Close();
            this.Controls.Add(btnFinish);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            TcpClientManager.Instance.OnCreateRoomResponse -= Instance_OnCreateRoomResponse;
            TcpClientManager.Instance.OnAddItemResponse -= Instance_OnAddItemResponse;
            TcpClientManager.Instance.OnErrorMessage -= Instance_OnErrorMessage;
            base.OnFormClosing(e);
        }
    }
}