namespace AuctionClient.Forms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblMainTitle = new System.Windows.Forms.Label();
            this.gbxLogin = new System.Windows.Forms.GroupBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtLoginPassword = new System.Windows.Forms.TextBox();
            this.txtLoginUsername = new System.Windows.Forms.TextBox();
            this.lblLoginPassword = new System.Windows.Forms.Label();
            this.lblLoginUsername = new System.Windows.Forms.Label();
            this.gbxRegister = new System.Windows.Forms.GroupBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.txtRegPassword = new System.Windows.Forms.TextBox();
            this.txtRegUsername = new System.Windows.Forms.TextBox();
            this.txtRegPhone = new System.Windows.Forms.TextBox();
            this.txtRegFullName = new System.Windows.Forms.TextBox();
            this.lblRegPassword = new System.Windows.Forms.Label();
            this.lblRegUsername = new System.Windows.Forms.Label();
            this.lblRegPhone = new System.Windows.Forms.Label();
            this.lblRegFullName = new System.Windows.Forms.Label();
            this.gbxLogin.SuspendLayout();
            this.gbxRegister.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMainTitle
            // 
            this.lblMainTitle.AutoSize = true;
            this.lblMainTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblMainTitle.Location = new System.Drawing.Point(180, 9);
            this.lblMainTitle.Name = "lblMainTitle";
            this.lblMainTitle.Size = new System.Drawing.Size(431, 41);
            this.lblMainTitle.TabIndex = 0;
            this.lblMainTitle.Text = "HỆ THỐNG ĐẤU GIÁ GIÁ RẺ";
            // 
            // gbxLogin
            // 
            this.gbxLogin.Controls.Add(this.btnLogin);
            this.gbxLogin.Controls.Add(this.txtLoginPassword);
            this.gbxLogin.Controls.Add(this.txtLoginUsername);
            this.gbxLogin.Controls.Add(this.lblLoginPassword);
            this.gbxLogin.Controls.Add(this.lblLoginUsername);
            this.gbxLogin.Location = new System.Drawing.Point(24, 66);
            this.gbxLogin.Name = "gbxLogin";
            this.gbxLogin.Size = new System.Drawing.Size(352, 350);
            this.gbxLogin.TabIndex = 1;
            this.gbxLogin.TabStop = false;
            this.gbxLogin.Text = "ĐĂNG NHẬP";
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(20, 240);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(164, 40);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "Kết nối & Đăng nhập";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtLoginPassword
            // 
            this.txtLoginPassword.Location = new System.Drawing.Point(20, 150);
            this.txtLoginPassword.Name = "txtLoginPassword";
            this.txtLoginPassword.PasswordChar = '*';
            this.txtLoginPassword.Size = new System.Drawing.Size(300, 27);
            this.txtLoginPassword.TabIndex = 3;
            // 
            // txtLoginUsername
            // 
            this.txtLoginUsername.Location = new System.Drawing.Point(20, 70);
            this.txtLoginUsername.Name = "txtLoginUsername";
            this.txtLoginUsername.Size = new System.Drawing.Size(300, 27);
            this.txtLoginUsername.TabIndex = 2;
            // 
            // lblLoginPassword
            // 
            this.lblLoginPassword.AutoSize = true;
            this.lblLoginPassword.Location = new System.Drawing.Point(20, 120);
            this.lblLoginPassword.Name = "lblLoginPassword";
            this.lblLoginPassword.Size = new System.Drawing.Size(73, 20);
            this.lblLoginPassword.TabIndex = 1;
            this.lblLoginPassword.Text = "Mật khẩu:";
            // 
            // lblLoginUsername
            // 
            this.lblLoginUsername.AutoSize = true;
            this.lblLoginUsername.Location = new System.Drawing.Point(20, 40);
            this.lblLoginUsername.Name = "lblLoginUsername";
            this.lblLoginUsername.Size = new System.Drawing.Size(110, 20);
            this.lblLoginUsername.TabIndex = 0;
            this.lblLoginUsername.Text = "Tên đăng nhập:";
            // 
            // gbxRegister
            // 
            this.gbxRegister.Controls.Add(this.btnRegister);
            this.gbxRegister.Controls.Add(this.txtRegPassword);
            this.gbxRegister.Controls.Add(this.txtRegUsername);
            this.gbxRegister.Controls.Add(this.txtRegPhone);
            this.gbxRegister.Controls.Add(this.txtRegFullName);
            this.gbxRegister.Controls.Add(this.lblRegPassword);
            this.gbxRegister.Controls.Add(this.lblRegUsername);
            this.gbxRegister.Controls.Add(this.lblRegPhone);
            this.gbxRegister.Controls.Add(this.lblRegFullName);
            this.gbxRegister.Location = new System.Drawing.Point(410, 66);
            this.gbxRegister.Name = "gbxRegister";
            this.gbxRegister.Size = new System.Drawing.Size(352, 350);
            this.gbxRegister.TabIndex = 2;
            this.gbxRegister.TabStop = false;
            this.gbxRegister.Text = "ĐĂNG KÝ TÀI KHOẢN";
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(20, 290);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(164, 40);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "Đăng ký";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // txtRegPassword
            // 
            this.txtRegPassword.Location = new System.Drawing.Point(20, 240);
            this.txtRegPassword.Name = "txtRegPassword";
            this.txtRegPassword.PasswordChar = '*';
            this.txtRegPassword.Size = new System.Drawing.Size(300, 27);
            this.txtRegPassword.TabIndex = 7;
            this.txtRegPassword.TextChanged += new System.EventHandler(this.txtRegPassword_TextChanged);
            // 
            // txtRegUsername
            // 
            this.txtRegUsername.Location = new System.Drawing.Point(20, 180);
            this.txtRegUsername.Name = "txtRegUsername";
            this.txtRegUsername.Size = new System.Drawing.Size(300, 27);
            this.txtRegUsername.TabIndex = 6;
            // 
            // txtRegPhone
            // 
            this.txtRegPhone.Location = new System.Drawing.Point(20, 120);
            this.txtRegPhone.Name = "txtRegPhone";
            this.txtRegPhone.Size = new System.Drawing.Size(300, 27);
            this.txtRegPhone.TabIndex = 5;
            // 
            // txtRegFullName
            // 
            this.txtRegFullName.Location = new System.Drawing.Point(20, 60);
            this.txtRegFullName.Name = "txtRegFullName";
            this.txtRegFullName.Size = new System.Drawing.Size(300, 27);
            this.txtRegFullName.TabIndex = 4;
            // 
            // lblRegPassword
            // 
            this.lblRegPassword.AutoSize = true;
            this.lblRegPassword.Location = new System.Drawing.Point(20, 215);
            this.lblRegPassword.Name = "lblRegPassword";
            this.lblRegPassword.Size = new System.Drawing.Size(73, 20);
            this.lblRegPassword.TabIndex = 3;
            this.lblRegPassword.Text = "Mật khẩu:";
            // 
            // lblRegUsername
            // 
            this.lblRegUsername.AutoSize = true;
            this.lblRegUsername.Location = new System.Drawing.Point(20, 155);
            this.lblRegUsername.Name = "lblRegUsername";
            this.lblRegUsername.Size = new System.Drawing.Size(110, 20);
            this.lblRegUsername.TabIndex = 2;
            this.lblRegUsername.Text = "Tên đăng nhập:";
            // 
            // lblRegPhone
            // 
            this.lblRegPhone.AutoSize = true;
            this.lblRegPhone.Location = new System.Drawing.Point(20, 95);
            this.lblRegPhone.Name = "lblRegPhone";
            this.lblRegPhone.Size = new System.Drawing.Size(100, 20);
            this.lblRegPhone.TabIndex = 1;
            this.lblRegPhone.Text = "Số điện thoại:";
            // 
            // lblRegFullName
            // 
            this.lblRegFullName.AutoSize = true;
            this.lblRegFullName.Location = new System.Drawing.Point(20, 35);
            this.lblRegFullName.Name = "lblRegFullName";
            this.lblRegFullName.Size = new System.Drawing.Size(76, 20);
            this.lblRegFullName.TabIndex = 0;
            this.lblRegFullName.Text = "Họ và tên:";
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbxRegister);
            this.Controls.Add(this.gbxLogin);
            this.Controls.Add(this.lblMainTitle);
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đấu Giá Trực Tuyến - Đăng Nhập";
            this.gbxLogin.ResumeLayout(false);
            this.gbxLogin.PerformLayout();
            this.gbxRegister.ResumeLayout(false);
            this.gbxRegister.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMainTitle;
        private System.Windows.Forms.GroupBox gbxLogin;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox txtLoginPassword;
        private System.Windows.Forms.TextBox txtLoginUsername;
        private System.Windows.Forms.Label lblLoginPassword;
        private System.Windows.Forms.Label lblLoginUsername;
        private System.Windows.Forms.GroupBox gbxRegister;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtRegPassword;
        private System.Windows.Forms.TextBox txtRegUsername;
        private System.Windows.Forms.TextBox txtRegPhone;
        private System.Windows.Forms.TextBox txtRegFullName;
        private System.Windows.Forms.Label lblRegPassword;
        private System.Windows.Forms.Label lblRegUsername;
        private System.Windows.Forms.Label lblRegPhone;
        private System.Windows.Forms.Label lblRegFullName;
    }
}
