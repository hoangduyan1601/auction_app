namespace AuctionClient.Forms
{
    partial class FormLiveRoom
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblCurrentPrice;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.TextBox txtBidAmount;
        private System.Windows.Forms.Button btnBid;
        private System.Windows.Forms.Label lblSeller;
        private System.Windows.Forms.RichTextBox rtbBroadcast;
        private System.Windows.Forms.Label lblDescription;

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
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblCurrentPrice = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.txtBidAmount = new System.Windows.Forms.TextBox();
            this.btnBid = new System.Windows.Forms.Button();
            this.lblSeller = new System.Windows.Forms.Label();
            this.rtbBroadcast = new System.Windows.Forms.RichTextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblItemName
            // 
            this.lblItemName.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblItemName.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblItemName.Location = new System.Drawing.Point(210, 60);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(400, 80);
            this.lblItemName.TabIndex = 0;
            this.lblItemName.Text = "Tên sản phẩm";
            this.lblItemName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblDescription.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescription.Location = new System.Drawing.Point(210, 145);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(400, 60);
            this.lblDescription.TabIndex = 7;
            this.lblDescription.Text = "Mô tả chi tiết...";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCurrentPrice
            // 
            this.lblCurrentPrice.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPrice.ForeColor = System.Drawing.Color.Crimson;
            this.lblCurrentPrice.Location = new System.Drawing.Point(210, 215);
            this.lblCurrentPrice.Name = "lblCurrentPrice";
            this.lblCurrentPrice.Size = new System.Drawing.Size(400, 40);
            this.lblCurrentPrice.TabIndex = 1;
            this.lblCurrentPrice.Text = "Giá hiện tại: 0 VNĐ";
            this.lblCurrentPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSeller
            // 
            this.lblSeller.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSeller.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblSeller.Location = new System.Drawing.Point(210, 255);
            this.lblSeller.Name = "lblSeller";
            this.lblSeller.Size = new System.Drawing.Size(400, 25);
            this.lblSeller.TabIndex = 5;
            this.lblSeller.Text = "Người bán: -";
            this.lblSeller.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTimer
            // 
            this.lblTimer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimer.AutoSize = true;
            this.lblTimer.BackColor = System.Drawing.Color.Transparent;
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTimer.Location = new System.Drawing.Point(340, 295);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(139, 60);
            this.lblTimer.TabIndex = 2;
            this.lblTimer.Text = "03:00";
            // 
            // txtBidAmount
            // 
            this.txtBidAmount.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtBidAmount.Location = new System.Drawing.Point(210, 365);
            this.txtBidAmount.Name = "txtBidAmount";
            this.txtBidAmount.PlaceholderText = "Mức giá bạn muốn đặt...";
            this.txtBidAmount.Size = new System.Drawing.Size(260, 36);
            this.txtBidAmount.TabIndex = 3;
            // 
            // btnBid
            // 
            this.btnBid.BackColor = System.Drawing.Color.Tomato;
            this.btnBid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBid.ForeColor = System.Drawing.Color.White;
            this.btnBid.Location = new System.Drawing.Point(480, 363);
            this.btnBid.Name = "btnBid";
            this.btnBid.Size = new System.Drawing.Size(130, 40);
            this.btnBid.TabIndex = 4;
            this.btnBid.Text = "ĐẶT GIÁ";
            this.btnBid.UseVisualStyleBackColor = false;
            this.btnBid.Click += new System.EventHandler(this.btnBid_Click);
            // 
            // rtbBroadcast
            // 
            this.rtbBroadcast.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbBroadcast.BackColor = System.Drawing.Color.WhiteSmoke;
            this.rtbBroadcast.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbBroadcast.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rtbBroadcast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.rtbBroadcast.Location = new System.Drawing.Point(630, 100);
            this.rtbBroadcast.Name = "rtbBroadcast";
            this.rtbBroadcast.ReadOnly = true;
            this.rtbBroadcast.Size = new System.Drawing.Size(250, 280);
            this.rtbBroadcast.TabIndex = 6;
            this.rtbBroadcast.Text = "";
            // 
            // FormLiveRoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.rtbBroadcast);
            this.Controls.Add(this.lblSeller);
            this.Controls.Add(this.btnBid);
            this.Controls.Add(this.txtBidAmount);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblCurrentPrice);
            this.Controls.Add(this.lblItemName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormLiveRoom";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phòng Đấu giá Trực tiếp";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormLiveRoom_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}