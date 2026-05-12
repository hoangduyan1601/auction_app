using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AuctionClient.Network;
using AuctionClient.Utils;

namespace AuctionClient.Forms
{
    public partial class FormDashboard : Form
    {
        private DataTable _roomsTable;
        private DataTable _myItemsTable;
        private DataTable _historyTable;
        private string _userFullName = "";
        private string _userPhone = "";

        public FormDashboard(string fullName, string phone)
        {
            _userFullName = fullName;
            _userPhone = phone;
            InitializeComponent();
            SetupDataGridViews();
            lblWelcome.Text = $"Xin chào, {_userFullName} ({_userPhone})";
            
            // Đăng ký sự kiện
            TcpClientManager.Instance.OnRoomsResponse += Instance_OnRoomsResponse;
            TcpClientManager.Instance.OnMyItemsResponse += Instance_OnMyItemsResponse;
            TcpClientManager.Instance.OnMyHistoryResponse += Instance_OnMyHistoryResponse;
            TcpClientManager.Instance.OnErrorMessage += Instance_OnErrorMessage;
        }

        private void SetupDataGridViews()
        {
            // Rooms Table
            _roomsTable = new DataTable();
            _roomsTable.Columns.Add("ID", typeof(int));
            _roomsTable.Columns.Add("Tên phòng", typeof(string));
            _roomsTable.Columns.Add("Người tạo", typeof(string));
            _roomsTable.Columns.Add("Bắt đầu", typeof(string));
            _roomsTable.Columns.Add("Trạng thái", typeof(string));
            
            dgvRooms.DataSource = _roomsTable;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.ReadOnly = true;

            if (!dgvRooms.Columns.Contains("colAction"))
            {
                DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
                btnCol.Name = "colAction";
                btnCol.HeaderText = "Thao tác";
                btnCol.Text = "Tham gia Phòng";
                btnCol.UseColumnTextForButtonValue = true;
                dgvRooms.Columns.Add(btnCol);
            }
            dgvRooms.CellContentClick += dgvRooms_CellContentClick;

            // My Items Table
            _myItemsTable = new DataTable();
            _myItemsTable.Columns.Add("ID", typeof(int));
            _myItemsTable.Columns.Add("Tên vật phẩm", typeof(string));
            _myItemsTable.Columns.Add("Phòng", typeof(string));
            _myItemsTable.Columns.Add("Giá khởi điểm", typeof(string));
            _myItemsTable.Columns.Add("Giá hiện tại", typeof(string));
            _myItemsTable.Columns.Add("Trạng thái", typeof(string));

            dgvMyItems.DataSource = _myItemsTable;
            dgvMyItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyItems.AllowUserToAddRows = false;
            dgvMyItems.ReadOnly = true;

            // History Table
            _historyTable = new DataTable();
            _historyTable.Columns.Add("ID", typeof(int));
            _historyTable.Columns.Add("Tên vật phẩm", typeof(string));
            _historyTable.Columns.Add("Phòng", typeof(string));
            _historyTable.Columns.Add("Giá thắng", typeof(string));
            _historyTable.Columns.Add("Trạng thái", typeof(string));

            dgvHistory.DataSource = _historyTable;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.ReadOnly = true;
        }

        private void dgvRooms_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRooms.Columns[e.ColumnIndex].Name == "colAction")
            {
                int roomId = (int)dgvRooms.Rows[e.RowIndex].Cells["ID"].Value;
                JoinRoom(roomId);
            }
        }

        private async void JoinRoom(int roomId)
        {
            // Mở Form trước để nó đăng ký (subscribe) các sự kiện mạng
            FormLiveRoom liveRoom = new FormLiveRoom(roomId, _userFullName); 
            liveRoom.Show();

            // Sau đó mới gửi lệnh tham gia để nhận dữ liệu từ server trả về
            await TcpClientManager.Instance.SendJoinRoom(roomId);
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            RefreshRooms();
        }

        private async void RefreshRooms()
        {
            await TcpClientManager.Instance.SendGetRooms();
        }

        private async void RefreshMyItems()
        {
            await TcpClientManager.Instance.SendGetMyItems();
        }

        private async void RefreshHistory()
        {
            await TcpClientManager.Instance.SendGetMyHistory();
        }

        private void Instance_OnRoomsResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnRoomsResponse(parts))); return; }

            _roomsTable.Rows.Clear();
            if (parts.Length < 2 || string.IsNullOrEmpty(parts[1])) return;

            string[] rooms = parts[1].Split(';');
            foreach (string roomStr in rooms)
            {
                string[] details = roomStr.Split(',');
                if (details.Length >= 5)
                {
                    string statusText = details[2] == "1" ? "Đang LIVE (Active)" : (details[2] == "0" ? "Chờ (Pending)" : "Đã đóng (Closed)");
                    _roomsTable.Rows.Add(int.Parse(details[0]), details[1], details[4], details[3], statusText);
                }
            }
        }

        private void Instance_OnMyItemsResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnMyItemsResponse(parts))); return; }

            _myItemsTable.Rows.Clear();
            if (parts.Length < 2 || string.IsNullOrEmpty(parts[1])) return;

            string[] items = parts[1].Split(';');
            foreach (string itemStr in items)
            {
                string[] details = itemStr.Split(',');
                if (details.Length >= 6)
                {
                    // Status: 0 = Pending, 1 = Active, 2 = Sold, 3 = Unsold
                    string statusText = details[5] switch
                    {
                        "0" => "Đang đợi",
                        "1" => "Đang lên sàn",
                        "2" => "Đã bán",
                        "3" => "Bị hủy/Ế",
                        _ => "Không xác định"
                    };
                    _myItemsTable.Rows.Add(int.Parse(details[0]), details[1], details[2], details[3], details[4], statusText);
                }
            }
        }

        private void Instance_OnMyHistoryResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnMyHistoryResponse(parts))); return; }

            _historyTable.Rows.Clear();
            if (parts.Length < 2 || string.IsNullOrEmpty(parts[1])) return;

            string[] items = parts[1].Split(';');
            foreach (string itemStr in items)
            {
                string[] details = itemStr.Split(',');
                if (details.Length >= 5)
                {
                    _historyTable.Rows.Add(int.Parse(details[0]), details[1], details[2], details[3], "Thắng cuộc (Đã bán)");
                }
            }
        }

        private void Instance_OnErrorMessage(string message)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnErrorMessage(message))); return; }
            MessageBox.Show(message, "Lỗi từ Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshRooms();
        }

        private void btnRefreshMyItems_Click(object sender, EventArgs e)
        {
            RefreshMyItems();
        }

        private void btnRefreshHistory_Click(object sender, EventArgs e)
        {
            RefreshHistory();
        }

        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControlMain.SelectedIndex)
            {
                case 0: RefreshRooms(); break;
                case 1: RefreshMyItems(); break;
                case 2: RefreshHistory(); break;
            }
        }

        private void btnCreateRoom_Click(object sender, EventArgs e)
        {
            FormRoomManager roomManager = new FormRoomManager();
            roomManager.ShowDialog();
            RefreshRooms();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            TcpClientManager.Instance.Disconnect();
            Application.Restart();
        }
    }
}