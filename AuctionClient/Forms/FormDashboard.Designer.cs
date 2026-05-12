namespace AuctionClient.Forms
{
    partial class FormDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabLobby;
        private System.Windows.Forms.TabPage tabMyItems;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.DataGridView dgvRooms;
        private System.Windows.Forms.DataGridView dgvMyItems;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnRefreshMyItems;
        private System.Windows.Forms.Button btnRefreshHistory;
        private System.Windows.Forms.Button btnCreateRoom;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabLobby = new System.Windows.Forms.TabPage();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnCreateRoom = new System.Windows.Forms.Button();
            this.tabMyItems = new System.Windows.Forms.TabPage();
            this.dgvMyItems = new System.Windows.Forms.DataGridView();
            this.btnRefreshMyItems = new System.Windows.Forms.Button();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.btnRefreshHistory = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabControlMain.SuspendLayout();
            this.tabLobby.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.tabMyItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyItems)).BeginInit();
            this.tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlMain.Controls.Add(this.tabLobby);
            this.tabControlMain.Controls.Add(this.tabMyItems);
            this.tabControlMain.Controls.Add(this.tabHistory);
            this.tabControlMain.Location = new System.Drawing.Point(12, 50);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(776, 388);
            this.tabControlMain.TabIndex = 6;
            this.tabControlMain.SelectedIndexChanged += new System.EventHandler(this.tabControlMain_SelectedIndexChanged);
            // 
            // tabLobby
            // 
            this.tabLobby.Controls.Add(this.dgvRooms);
            this.tabLobby.Controls.Add(this.btnRefresh);
            this.tabLobby.Controls.Add(this.btnCreateRoom);
            this.tabLobby.Location = new System.Drawing.Point(4, 29);
            this.tabLobby.Name = "tabLobby";
            this.tabLobby.Padding = new System.Windows.Forms.Padding(3);
            this.tabLobby.Size = new System.Drawing.Size(768, 355);
            this.tabLobby.TabIndex = 0;
            this.tabLobby.Text = "Sảnh chờ (Danh sách Phòng)";
            this.tabLobby.UseVisualStyleBackColor = true;
            // 
            // dgvRooms
            // 
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRooms.Location = new System.Drawing.Point(6, 45);
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.RowHeadersWidth = 51;
            this.dgvRooms.Size = new System.Drawing.Size(756, 304);
            this.dgvRooms.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(662, 6);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 33);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnCreateRoom
            // 
            this.btnCreateRoom.Location = new System.Drawing.Point(6, 6);
            this.btnCreateRoom.Name = "btnCreateRoom";
            this.btnCreateRoom.Size = new System.Drawing.Size(200, 33);
            this.btnCreateRoom.TabIndex = 4;
            this.btnCreateRoom.Text = "+ Tạo phòng đấu giá mới";
            this.btnCreateRoom.UseVisualStyleBackColor = true;
            this.btnCreateRoom.Click += new System.EventHandler(this.btnCreateRoom_Click);
            // 
            // tabMyItems
            // 
            this.tabMyItems.Controls.Add(this.dgvMyItems);
            this.tabMyItems.Controls.Add(this.btnRefreshMyItems);
            this.tabMyItems.Location = new System.Drawing.Point(4, 29);
            this.tabMyItems.Name = "tabMyItems";
            this.tabMyItems.Padding = new System.Windows.Forms.Padding(3);
            this.tabMyItems.Size = new System.Drawing.Size(768, 355);
            this.tabMyItems.TabIndex = 1;
            this.tabMyItems.Text = "Quản lý hàng đang bán";
            this.tabMyItems.UseVisualStyleBackColor = true;
            // 
            // dgvMyItems
            // 
            this.dgvMyItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyItems.Location = new System.Drawing.Point(6, 45);
            this.dgvMyItems.Name = "dgvMyItems";
            this.dgvMyItems.RowHeadersWidth = 51;
            this.dgvMyItems.Size = new System.Drawing.Size(756, 304);
            this.dgvMyItems.TabIndex = 0;
            // 
            // btnRefreshMyItems
            // 
            this.btnRefreshMyItems.Location = new System.Drawing.Point(662, 6);
            this.btnRefreshMyItems.Name = "btnRefreshMyItems";
            this.btnRefreshMyItems.Size = new System.Drawing.Size(100, 33);
            this.btnRefreshMyItems.TabIndex = 3;
            this.btnRefreshMyItems.Text = "Làm mới";
            this.btnRefreshMyItems.UseVisualStyleBackColor = true;
            this.btnRefreshMyItems.Click += new System.EventHandler(this.btnRefreshMyItems_Click);
            // 
            // tabHistory
            // 
            this.tabHistory.Controls.Add(this.dgvHistory);
            this.tabHistory.Controls.Add(this.btnRefreshHistory);
            this.tabHistory.Location = new System.Drawing.Point(4, 29);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Size = new System.Drawing.Size(768, 355);
            this.tabHistory.TabIndex = 2;
            this.tabHistory.Text = "Lịch sử đấu giá/Thắng cuộc";
            this.tabHistory.UseVisualStyleBackColor = true;
            // 
            // dgvHistory
            // 
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Location = new System.Drawing.Point(6, 45);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.RowHeadersWidth = 51;
            this.dgvHistory.Size = new System.Drawing.Size(756, 304);
            this.dgvHistory.TabIndex = 0;
            // 
            // btnRefreshHistory
            // 
            this.btnRefreshHistory.Location = new System.Drawing.Point(662, 6);
            this.btnRefreshHistory.Name = "btnRefreshHistory";
            this.btnRefreshHistory.Size = new System.Drawing.Size(100, 33);
            this.btnRefreshHistory.TabIndex = 3;
            this.btnRefreshHistory.Text = "Làm mới";
            this.btnRefreshHistory.UseVisualStyleBackColor = true;
            this.btnRefreshHistory.Click += new System.EventHandler(this.btnRefreshHistory_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(12, 15);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(250, 23);
            this.lblWelcome.TabIndex = 3;
            this.lblWelcome.Text = "Xin chào, Nguyễn Văn A...";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Location = new System.Drawing.Point(688, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblWelcome);
            this.Name = "FormDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard - Hệ thống Đấu giá";
            this.Load += new System.EventHandler(this.FormDashboard_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabLobby.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.tabMyItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyItems)).EndInit();
            this.tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}