using System;
using System.Windows.Forms;
using AuctionClient.Network;
using AuctionClient.Utils;
using System.Drawing;
using System.Globalization;

namespace AuctionClient.Forms
{
    public partial class FormLiveRoom : Form
    {
        private int _roomId;
        private string _myFullName;
        private int _currentItemId = -1;
        private Button btnBuyNow;
        
        private ListBox lstQueue;
        private Label lblServerTime;
        private decimal _minNextBid = 0;
        
        private Button btnPlus100k;
        private Button btnPlus500k;
        private Button btnPlus1M;

        public FormLiveRoom(int roomId, string myFullName)
        {
            _roomId = roomId;
            _myFullName = myFullName;
            InitializeComponent();
            SetupProfessionalUI();
            
            TcpClientManager.Instance.OnTimerBroadcast += Instance_OnTimerBroadcast;
            TcpClientManager.Instance.OnWarningBroadcast += Instance_OnWarningBroadcast;
            TcpClientManager.Instance.OnNewBidBroadcast += Instance_OnNewBidBroadcast;
            TcpClientManager.Instance.OnSoldBroadcast += Instance_OnSoldBroadcast;
            TcpClientManager.Instance.OnItemInfoResponse += Instance_OnItemInfoResponse;
            TcpClientManager.Instance.OnItemQueueResponse += Instance_OnItemQueueResponse;
            TcpClientManager.Instance.OnBidHistoryResponse += Instance_OnBidHistoryResponse;
        }

        private void AppendLog(string message, Color color, bool isBold = false)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => AppendLog(message, color, isBold))); return; }
            
            rtbBroadcast.SelectionStart = rtbBroadcast.TextLength;
            rtbBroadcast.SelectionLength = 0;
            rtbBroadcast.SelectionColor = color;
            if (isBold) rtbBroadcast.SelectionFont = new Font(rtbBroadcast.Font, FontStyle.Bold);
            else rtbBroadcast.SelectionFont = new Font(rtbBroadcast.Font, FontStyle.Regular);

            rtbBroadcast.AppendText(message + Environment.NewLine);
            rtbBroadcast.SelectionColor = rtbBroadcast.ForeColor;
            rtbBroadcast.ScrollToCaret();
        }

        private void Instance_OnBidHistoryResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnBidHistoryResponse(parts))); return; }
            if (parts.Length < 3 || int.Parse(parts[1]) != _roomId) return;

            string[] bids = parts[2].Split(';');
            foreach (string bidStr in bids)
            {
                string[] details = bidStr.Split(',');
                if (details.Length >= 3)
                {
                    string time = details[0];
                    string name = details[1];
                    string amount = FormatPrice(details[2]);
                    AppendLog($"💰 [{time}] {name} đặt: {amount} VNĐ", Color.Black);
                }
            }
        }

        private void SetupProfessionalUI()
        {
            this.Size = new Size(1000, 620);
            this.Text = "SÀN ĐẤU GIÁ TRỰC TIẾP - LIVE AUCTION";

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(41, 128, 185) };
            Label lblHeaderTitle = new Label { Text = "🔴 PHÒNG ĐẤU GIÁ TRỰC TUYẾN", ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(10, 12), AutoSize = true };
            lblServerTime = new Label { Text = "Server Time: --:--:--", ForeColor = Color.White, Font = new Font("Segoe UI", 10), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(800, 15), AutoSize = true };
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblServerTime);
            this.Controls.Add(pnlHeader);

            GroupBox gbQueue = new GroupBox { Text = "HÀNG ĐỢI (QUEUE)", Location = new Point(10, 60), Size = new Size(200, 480), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lstQueue = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9) };
            gbQueue.Controls.Add(lstQueue);
            this.Controls.Add(gbQueue);

            btnBuyNow = new Button { 
                Text = "⚡ MUA NGAY (BUY IT NOW)", 
                Location = new Point(220, 505), 
                Size = new Size(400, 50),
                BackColor = Color.FromArgb(243, 156, 18),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false 
            };
            btnBuyNow.Click += async (s, e) => {
                if (_currentItemId > 0) await TcpClientManager.Instance.SendBuyNow(_currentItemId);
            };
            this.Controls.Add(btnBuyNow);

            Button btnLeave = new Button { 
                Text = "Rời phòng", 
                Location = new Point(890, 60), 
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnLeave.Click += (s, e) => this.Close();
            this.Controls.Add(btnLeave);

            lblItemName.Location = new Point(220, 70);
            lblItemName.Width = 400;
            lblDescription.Location = new Point(220, 150);
            lblDescription.Width = 400;
            lblCurrentPrice.Location = new Point(220, 220);
            lblCurrentPrice.Width = 400;
            lblSeller.Location = new Point(220, 260);
            lblSeller.Width = 400;
            lblTimer.Location = new Point(350, 300);
            
            txtBidAmount.Location = new Point(220, 420);
            txtBidAmount.Width = 250;
            btnBid.Location = new Point(480, 418);
            btnBid.Width = 140;

            btnPlus100k = new Button { Text = "+100k", Location = new Point(220, 465), Size = new Size(60, 25), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8) };
            btnPlus500k = new Button { Text = "+500k", Location = new Point(285, 465), Size = new Size(60, 25), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8) };
            btnPlus1M = new Button { Text = "+1M", Location = new Point(350, 465), Size = new Size(60, 25), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8) };
            btnPlus100k.Click += (s, e) => AddToBid(100000);
            btnPlus500k.Click += (s, e) => AddToBid(500000);
            btnPlus1M.Click += (s, e) => AddToBid(1000000);
            this.Controls.Add(btnPlus100k);
            this.Controls.Add(btnPlus500k);
            this.Controls.Add(btnPlus1M);

            rtbBroadcast.Location = new Point(640, 100);
            rtbBroadcast.Width = 340;
            rtbBroadcast.Height = 400;

            Label lblHistoryHeader = new Label { Text = "LỊCH SỬ GIAO DỊCH (BROADCAST)", Location = new Point(640, 75), Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
            this.Controls.Add(lblHistoryHeader);
        }

        private void AddToBid(decimal amount)
        {
            string cleanText = txtBidAmount.Text.Replace(".", "").Replace(",", "").Replace(" VNĐ", "");
            if (decimal.TryParse(cleanText, out decimal currentInput))
            {
                txtBidAmount.Text = (currentInput + amount).ToString("N0", new CultureInfo("vi-VN"));
            }
        }

        private string FormatPrice(string rawPrice)
        {
            if (decimal.TryParse(rawPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
            {
                return price.ToString("N0", new CultureInfo("vi-VN"));
            }
            return rawPrice;
        }

        private void Instance_OnItemQueueResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnItemQueueResponse(parts))); return; }
            if (parts.Length < 3 || int.Parse(parts[1]) != _roomId) return;
            lstQueue.Items.Clear();
            if (string.IsNullOrEmpty(parts[2])) return;
            string[] items = parts[2].Split(';');
            int count = 1;
            foreach (string itemStr in items)
            {
                string[] details = itemStr.Split(',');
                if (details.Length >= 2) {
                    lstQueue.Items.Add($"{count}. {details[0]} ({details[1]})");
                    count++;
                }
            }
        }

        private void Instance_OnWarningBroadcast(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnWarningBroadcast(parts))); return; }
            if (parts.Length < 4 || int.Parse(parts[1]) != _roomId) return;
            string msg = parts[3];
            lblTimer.Text = msg;
            lblTimer.ForeColor = Color.OrangeRed;
            AppendLog($"⚠️ [HỆ THỐNG] {msg}", Color.OrangeRed, true);
        }

        public void SetItemInfo(string name, string price, string seller, string desc)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => SetItemInfo(name, price, seller, desc))); return; }
            decimal.TryParse(price, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal currentPriceDec);
            _minNextBid = currentPriceDec + 100000;
            lblItemName.Text = name;
            lblCurrentPrice.Text = $"Giá hiện tại: {FormatPrice(price)} VNĐ";
            lblSeller.Text = $"Người bán: {seller}";
            
            bool hasItem = _currentItemId > 0;
            bool isMyItem = (seller == _myFullName);

            if (hasItem && isMyItem)
            {
                lblDescription.Text = "(Bạn là người bán - Đang theo dõi)";
                lblDescription.ForeColor = Color.Blue;
                lblDescription.Font = new Font(lblDescription.Font, FontStyle.Bold);
            }
            else
            {
                lblDescription.Text = desc;
                lblDescription.ForeColor = Color.DimGray;
                lblDescription.Font = new Font(lblDescription.Font, FontStyle.Italic);
            }

            btnBid.Visible = hasItem && !isMyItem;
            txtBidAmount.Visible = hasItem && !isMyItem;
            btnPlus100k.Visible = hasItem && !isMyItem;
            btnPlus500k.Visible = hasItem && !isMyItem;
            btnPlus1M.Visible = hasItem && !isMyItem;
            if (hasItem && !isMyItem) txtBidAmount.Text = _minNextBid.ToString("N0", new CultureInfo("vi-VN"));
        }

        private void Instance_OnTimerBroadcast(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnTimerBroadcast(parts))); return; }
            if (parts.Length >= 3 && int.Parse(parts[1]) == _roomId)
            {
                int seconds = int.Parse(parts[2]);
                TimeSpan t = TimeSpan.FromSeconds(seconds);
                lblTimer.Text = t.ToString(@"mm\:ss");
                lblServerTime.Text = $"Server Time: {DateTime.Now:HH:mm:ss}";
                if (seconds <= 10) lblTimer.ForeColor = Color.Red;
                else lblTimer.ForeColor = Color.RoyalBlue;
            }
        }

        private void Instance_OnNewBidBroadcast(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnNewBidBroadcast(parts))); return; }
            if (parts.Length >= 5 && int.Parse(parts[1]) == _roomId)
            {
                decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal newPrice);
                _minNextBid = newPrice + 100000;
                lblCurrentPrice.Text = $"Giá hiện tại: {FormatPrice(parts[3])} VNĐ";
                AppendLog($"💰 [{DateTime.Now:HH:mm:ss}] {parts[4]} đặt: {FormatPrice(parts[3])} VNĐ", Color.Black);
                lblTimer.ForeColor = Color.RoyalBlue;
                if (btnBid.Visible) txtBidAmount.Text = _minNextBid.ToString("N0", new CultureInfo("vi-VN"));
            }
        }

        private void Instance_OnSoldBroadcast(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnSoldBroadcast(parts))); return; }
            if (parts.Length < 5 || int.Parse(parts[1]) != _roomId) return;
            string result = parts[3] == "None" ? "Không có người mua" : $"Người thắng: {parts[3]}";
            string finalPrice = FormatPrice(parts[4]);
            AppendLog($"🏁 [KẾT THÚC] {result} - Giá cuối: {finalPrice}", Color.Green, true);
            MessageBox.Show($"PHIÊN ĐẤU GIÁ KẾT THÚC!\n{result}\nGiá cuối: {finalPrice}", "Thông báo");
            _currentItemId = -1;
            SetItemInfo("Đang chờ vật phẩm tiếp theo...", "0", "-", "Phiên đấu giá sẽ sớm tiếp tục.");
            btnBuyNow.Visible = false;
        }

        private void Instance_OnItemInfoResponse(string[] parts)
        {
            if (this.InvokeRequired) { this.Invoke(new Action(() => Instance_OnItemInfoResponse(parts))); return; }
            if (parts[0] == "RES_ITEM_INFO" && parts.Length >= 7)
            {
                if (int.Parse(parts[1]) != _roomId) return;
                
                _currentItemId = int.Parse(parts[2]);
                string desc = parts.Length > 7 ? parts[7] : "Không có mô tả.";
                string seller = parts[5];
                SetItemInfo(parts[3], parts[4], seller, desc);
                if (_currentItemId > 0 && parts.Length > 6 && !string.IsNullOrEmpty(parts[6]) && seller != _myFullName)
                {
                    btnBuyNow.Text = $"⚡ MUA NGAY (Buy It Now): {FormatPrice(parts[6])} VNĐ";
                    btnBuyNow.Visible = true;
                }
                else { btnBuyNow.Visible = false; }
                if (_currentItemId > 0) AppendLog($"📦 [MỚI] Bắt đầu đấu giá: {parts[3]}", Color.Blue, true);
            }
        }

        private async void btnBid_Click(object sender, EventArgs e)
        {
            string cleanPrice = txtBidAmount.Text.Replace(".", "").Replace(",", "");
            if (decimal.TryParse(cleanPrice, out decimal amount))
            {
                if (_currentItemId > 0) await TcpClientManager.Instance.SendBid(_currentItemId, amount);
            }
            else { MessageBox.Show("Vui lòng nhập số tiền hợp lệ!"); }
        }

        private void FormLiveRoom_FormClosing(object sender, FormClosingEventArgs e)
        {
            _ = TcpClientManager.Instance.SendLeaveRoom(_roomId);
            TcpClientManager.Instance.OnTimerBroadcast -= Instance_OnTimerBroadcast;
            TcpClientManager.Instance.OnWarningBroadcast -= Instance_OnWarningBroadcast;
            TcpClientManager.Instance.OnNewBidBroadcast -= Instance_OnNewBidBroadcast;
            TcpClientManager.Instance.OnSoldBroadcast -= Instance_OnSoldBroadcast;
            TcpClientManager.Instance.OnItemInfoResponse -= Instance_OnItemInfoResponse;
            TcpClientManager.Instance.OnItemQueueResponse -= Instance_OnItemQueueResponse;
            TcpClientManager.Instance.OnBidHistoryResponse -= Instance_OnBidHistoryResponse;
        }
    }
}