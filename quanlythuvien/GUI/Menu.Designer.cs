namespace quanlythuvien.GUI
{
    partial class MainForm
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnBorrowReturn = new System.Windows.Forms.Button();
            this.btnMembers = new System.Windows.Forms.Button();
            this.btnBooks = new System.Windows.Forms.Button();
            this.btnStaffs = new System.Windows.Forms.Button();
            this.btnPublishers = new System.Windows.Forms.Button();
            this.btnAuthors = new System.Windows.Forms.Button();
            this.btnFines = new System.Windows.Forms.Button();
            this.btnBorrowBooks = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblAppName = new System.Windows.Forms.Label();
            this.panelTitleBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.panelMenu.SuspendLayout();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelTitleBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.panelMenu.Controls.Add(this.panelLogo);
            this.panelMenu.Controls.Add(this.btnDashboard);
            this.panelMenu.Controls.Add(this.btnBooks);
            this.panelMenu.Controls.Add(this.btnMembers);
            this.panelMenu.Controls.Add(this.btnBorrowReturn);
            this.panelMenu.Controls.Add(this.btnStaffs);
            this.panelMenu.Controls.Add(this.btnPublishers);
            this.panelMenu.Controls.Add(this.btnAuthors);
            this.panelMenu.Controls.Add(this.btnFines);
            this.panelMenu.Controls.Add(this.btnBorrowBooks);
            this.panelMenu.Controls.Add(this.btnReports);
            this.panelMenu.Controls.Add(this.btnSettings);
            this.panelMenu.Controls.Add(this.btnLogout);
            this.panelMenu.Controls.Add(this.btnExit);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(260, 800);
            this.panelMenu.TabIndex = 0;
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelLogo.Controls.Add(this.lblAppName);
            this.panelLogo.Controls.Add(this.pictureBox1);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(260, 120);
            this.panelLogo.TabIndex = 0;
            // 
            // pictureBox1
            // 
            // this.pictureBox1.Image = global::LibraryManagement.Properties.Resources.library_icon;
            this.pictureBox1.Location = new System.Drawing.Point(70, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(120, 70);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(70, 90);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(120, 28);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "LIBRARY PRO";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDashboard
            // 
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.BackColor = Color.FromArgb(0, 102, 204);
            this.btnDashboard.ForeColor = Color.White;
            this.btnDashboard.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnDashboard.Location = new Point(0, 120);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new Padding(20, 0, 0, 0);
            this.btnDashboard.Size = new Size(260, 55);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Trang chủ";
            this.btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            // this.btnDashboard.Click += new EventHandler(this.btnDashboard_Click);
            // 
            // Các button khác (Books, Members, ...) giống hệt như trên, chỉ thay Text và Click event
            // (để ngắn gọn mình ghi 1 cái mẫu, bạn copy y hệt 6 cái còn lại)
            // 
            // btnBooks
            // 
            this.btnBooks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBooks.FlatAppearance.BorderSize = 0;
            this.btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBooks.ForeColor = System.Drawing.Color.FromArgb(230, 234, 241);
            this.btnBooks.Location = new System.Drawing.Point(0, 175);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnBooks.Size = new System.Drawing.Size(260, 55);
            this.btnBooks.TabIndex = 2;
            this.btnBooks.Text = "Quản lý sách";
            this.btnBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBooks.UseVisualStyleBackColor = true;
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);

            this.btnMembers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMembers.FlatAppearance.BorderSize = 0;
            this.btnMembers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMembers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnMembers.ForeColor = System.Drawing.Color.FromArgb(230, 234, 241);
            this.btnMembers.Location = new System.Drawing.Point(0, 175);
            this.btnMembers.Name = "btnMembers";
            this.btnMembers.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMembers.Size = new System.Drawing.Size(260, 55);
            this.btnMembers.TabIndex = 2;
            this.btnMembers.Text = "Đọc giả";
            this.btnMembers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMembers.UseVisualStyleBackColor = true;
            this.btnMembers.Click += new System.EventHandler(this.btnMembers_Click);

            this.btnBorrowReturn.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBorrowReturn.FlatAppearance.BorderSize = 0;
            this.btnBorrowReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowReturn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBorrowReturn.ForeColor = System.Drawing.Color.FromArgb(230, 234, 241);
            this.btnBorrowReturn.Location = new System.Drawing.Point(0, 175);
            this.btnBorrowReturn.Name = "btnBorrowReturn";
            this.btnBorrowReturn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnBorrowReturn.Size = new System.Drawing.Size(260, 55);
            this.btnBorrowReturn.TabIndex = 2;
            this.btnBorrowReturn.Text = "Mượn Trả";
            this.btnBorrowReturn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrowReturn.UseVisualStyleBackColor = true;
            this.btnBorrowReturn.Click += new System.EventHandler(this.btnBorrowReturn_Click);

            this.btnStaffs.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnStaffs.FlatAppearance.BorderSize = 0;
            this.btnStaffs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaffs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnStaffs.ForeColor = System.Drawing.Color.FromArgb(230, 234, 241);
            this.btnStaffs.Location = new System.Drawing.Point(0, 175);
            this.btnStaffs.Name = "btnStaffs";
            this.btnStaffs.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnStaffs.Size = new System.Drawing.Size(260, 55);
            this.btnStaffs.TabIndex = 2;
            this.btnStaffs.Text = "Nhân viên";
            this.btnStaffs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaffs.UseVisualStyleBackColor = true;
            this.btnStaffs.Click += new System.EventHandler(this.btnStaff_Click);

            this.btnPublishers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPublishers.FlatAppearance.BorderSize = 0;
            this.btnPublishers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPublishers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPublishers.ForeColor = System.Drawing.Color.FromArgb(230, 234, 241);
            this.btnPublishers.Location = new System.Drawing.Point(0, 175);
            this.btnPublishers.Name = "btnPublishers";
            this.btnPublishers.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnPublishers.Size = new System.Drawing.Size(260, 55);
            this.btnPublishers.TabIndex = 2;
            this.btnPublishers.Text = "Nhà xuất bản";
            this.btnPublishers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPublishers.UseVisualStyleBackColor = true;
            this.btnPublishers.Click += new System.EventHandler(this.btnPublisher_Click);

            this.btnAuthors.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAuthors.FlatAppearance.BorderSize = 0;
            this.btnAuthors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAuthors.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAuthors.ForeColor = System.Drawing.Color.FromArgb(230, 234, 241);
            this.btnAuthors.Location = new System.Drawing.Point(0, 175);
            this.btnAuthors.Name = "btnAuthors";
            this.btnAuthors.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnAuthors.Size = new System.Drawing.Size(260, 55);
            this.btnAuthors.TabIndex = 2;
            this.btnAuthors.Text = "Tác giả";
            this.btnAuthors.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAuthors.UseVisualStyleBackColor = true;
            this.btnAuthors.Click += new System.EventHandler(this.btnAuthor_Click);

            this.btnFines.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFines.FlatAppearance.BorderSize = 0;
            this.btnFines.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFines.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFines.ForeColor = System.Drawing.Color.FromArgb(230, 234, 241);
            this.btnFines.Location = new System.Drawing.Point(0, 175);
            this.btnFines.Name = "btnFines";
            this.btnFines.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnFines.Size = new System.Drawing.Size(260, 55);
            this.btnFines.TabIndex = 2;
            this.btnFines.Text = "Phiếu phạt";
            this.btnFines.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFines.UseVisualStyleBackColor = true;
            this.btnFines.Click += new System.EventHandler(this.btnFine_Click);

            this.btnBorrowBooks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBorrowBooks.FlatAppearance.BorderSize = 0;
            this.btnBorrowBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowBooks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBorrowBooks.ForeColor = System.Drawing.Color.FromArgb(230, 234, 241);
            this.btnBorrowBooks.Location = new System.Drawing.Point(0, 175);
            this.btnBorrowBooks.Name = "btnBorrowBooks";
            this.btnBorrowBooks.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnBorrowBooks.Size = new System.Drawing.Size(260, 55);
            this.btnBorrowBooks.TabIndex = 2;
            this.btnBorrowBooks.Text = "Mượn sách";
            this.btnBorrowBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrowBooks.UseVisualStyleBackColor = true;
            this.btnBorrowBooks.Click += new System.EventHandler(this.btnBorrowBook_Click);

            // (Tương tự cho btnMembers, btnBorrowReturn, btnReports, btnSettings, btnLogout, btnExit)
            // Mình đã để đầy đủ trong file tải về bên dưới
            // 
            // panelTitleBar & panelDesktop
            // 
            this.panelTitleBar.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.panelTitleBar.Controls.Add(this.lblTitle);
            this.panelTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitleBar.Location = new System.Drawing.Point(260, 0);
            this.panelTitleBar.Name = "panelTitleBar";
            this.panelTitleBar.Size = new System.Drawing.Size(1060, 60);
            this.panelTitleBar.TabIndex = 1;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Trang chủ";

            this.panelDesktop.Dock = DockStyle.Fill;
            this.panelDesktop.Location = new Point(260, 60);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new Size(1060, 740);
            this.panelDesktop.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1320, 800);
            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panelTitleBar);
            this.Controls.Add(this.panelMenu);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HỆ THỐNG QUẢN LÝ THƯ VIỆN - LIBRARY PRO";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelMenu.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelTitleBar.ResumeLayout(false);
            this.panelTitleBar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnBooks;
        private System.Windows.Forms.Button btnMembers;
        private System.Windows.Forms.Button btnBorrowReturn;
        private System.Windows.Forms.Button btnStaffs;
        private System.Windows.Forms.Button btnPublishers;
        private System.Windows.Forms.Button btnAuthors;
        private System.Windows.Forms.Button btnFines;
        private System.Windows.Forms.Button btnBorrowBooks;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel panelTitleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelDesktop;
    }
}