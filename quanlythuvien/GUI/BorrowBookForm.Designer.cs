namespace quanlythuvien.GUI
{
    partial class BorrowBookForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupInfo = new System.Windows.Forms.GroupBox();
            this.lblMember = new System.Windows.Forms.Label();
            this.cboMember = new System.Windows.Forms.ComboBox();
            this.lblBorrowDate = new System.Windows.Forms.Label();
            this.dtpBorrowDate = new System.Windows.Forms.DateTimePicker();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchBook = new System.Windows.Forms.TextBox();
            this.dgvAvailable = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelCartHeader = new System.Windows.Forms.Panel();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.lblCartCount = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnRemoveFromCart = new System.Windows.Forms.Button();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCreateBorrow = new System.Windows.Forms.Button();

            this.groupInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailable)).BeginInit();
            this.panelRight.SuspendLayout();
            this.panelCartHeader.SuspendLayout();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // groupInfo – ĐÃ CÓ ĐỦ: Người mượn + Ngày mượn + Hạn trả
            this.groupInfo.Controls.Add(this.dtpDueDate);
            this.groupInfo.Controls.Add(this.lblDueDate);
            this.groupInfo.Controls.Add(this.dtpBorrowDate);
            this.groupInfo.Controls.Add(this.lblBorrowDate);
            this.groupInfo.Controls.Add(this.cboMember);
            this.groupInfo.Controls.Add(this.lblMember);
            this.groupInfo.Location = new System.Drawing.Point(12, 12);
            this.groupInfo.Size = new System.Drawing.Size(1176, 110);
            this.groupInfo.TabIndex = 1;
            this.groupInfo.TabStop = false;
            this.groupInfo.Text = "Thông tin mượn sách";
            this.groupInfo.Dock = DockStyle.Top;

            this.lblMember.AutoSize = true; this.lblMember.Font = new Font("Segoe UI", 9.75F); this.lblMember.Location = new Point(20, 30); this.lblMember.Text = "Độc giả:";
            this.cboMember.DropDownStyle = ComboBoxStyle.DropDownList; this.cboMember.Location = new Point(120, 28); this.cboMember.Size = new Size(400, 30);

            this.lblBorrowDate.AutoSize = true; this.lblBorrowDate.Font = new Font("Segoe UI", 9.75F); this.lblBorrowDate.Location = new Point(20, 70); this.lblBorrowDate.Text = "Ngày mượn:";
            this.dtpBorrowDate.CustomFormat = "dd/MM/yyyy"; this.dtpBorrowDate.Format = DateTimePickerFormat.Custom; this.dtpBorrowDate.Location = new Point(120, 68); this.dtpBorrowDate.Size = new Size(150, 28);

            this.lblDueDate.AutoSize = true; this.lblDueDate.Font = new Font("Segoe UI", 9.75F); this.lblDueDate.Location = new Point(350, 70); this.lblDueDate.Text = "Hạn trả:";
            this.dtpDueDate.CustomFormat = "dd/MM/yyyy"; this.dtpDueDate.Format = DateTimePickerFormat.Custom; this.dtpDueDate.Location = new Point(450, 68); this.dtpDueDate.Size = new Size(150, 28);

            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(50, 192);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Vertical;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panelLeft);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Dock = DockStyle.Fill;
            this.splitContainer1.FixedPanel = FixedPanel.None;
            this.splitContainer1.Location = new Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = Orientation.Vertical;
            this.splitContainer1.Panel1.Controls.Add(this.panelLeft);
            this.splitContainer1.Panel2.Controls.Add(this.panelRight);
            this.splitContainer1.Panel2MinSize = 400;
            this.splitContainer1.Size = new Size(1176, 468);
            this.splitContainer1.SplitterDistance = 650;     // ← 700px cho bên trái → ~60%
            this.splitContainer1.SplitterWidth = 8;
            this.splitContainer1.TabIndex = 2;
            // 
            // panelLeft
            // 
            this.panelLeft.Controls.Add(this.lblSearch);
            this.panelLeft.Controls.Add(this.txtSearchBook);
            this.panelLeft.Controls.Add(this.dgvAvailable);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(760, 468);
            this.panelLeft.TabIndex = 0;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSearch.Location = new System.Drawing.Point(12, 15);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(72, 23);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Tìm sách:";
            // 
            // txtSearchBook
            // 
            this.txtSearchBook.Location = new System.Drawing.Point(90, 13);
            this.txtSearchBook.Name = "txtSearchBook";
            this.txtSearchBook.Size = new System.Drawing.Size(300, 28);
            this.txtSearchBook.TabIndex = 1;
            // 
            // dgvAvailable
            // 
            this.dgvAvailable.AllowUserToAddRows = false;
            this.dgvAvailable.AllowUserToDeleteRows = false;
            this.dgvAvailable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAvailable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAvailable.Location = new System.Drawing.Point(12, 50);
            this.dgvAvailable.Name = "dgvAvailable";
            this.dgvAvailable.ReadOnly = true;
            this.dgvAvailable.RowTemplate.Height = 30;
            this.dgvAvailable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAvailable.Size = new System.Drawing.Size(500, 406);
            this.dgvAvailable.TabIndex = 2;
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.panelCartHeader);
            this.panelRight.Controls.Add(this.panelButtons);
            this.panelRight.Controls.Add(this.dgvCart);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(600, 468);
            this.panelRight.TabIndex = 0;
            // 
            // panelCartHeader
            // 
            this.panelCartHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.panelCartHeader.Controls.Add(this.btnClearCart);
            this.panelCartHeader.Controls.Add(this.lblCartCount);
            this.panelCartHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCartHeader.Location = new System.Drawing.Point(0, 0);
            this.panelCartHeader.Name = "panelCartHeader";
            this.panelCartHeader.Padding = new System.Windows.Forms.Padding(10);
            this.panelCartHeader.Size = new System.Drawing.Size(408, 50);
            this.panelCartHeader.TabIndex = 0;
            // 
            // btnClearCart
            // 
            this.btnClearCart.Location = new System.Drawing.Point(280, 10);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(100, 30);
            this.btnClearCart.TabIndex = 1;
            this.btnClearCart.Text = "Làm trống";
            this.btnClearCart.UseVisualStyleBackColor = true;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            // 
            // lblCartCount
            // 
            this.lblCartCount.AutoSize = true;
            this.lblCartCount.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCartCount.Location = new System.Drawing.Point(10, 15);
            this.lblCartCount.Name = "lblCartCount";
            this.lblCartCount.Size = new System.Drawing.Size(110, 23);
            this.lblCartCount.TabIndex = 0;
            this.lblCartCount.Text = "Giỏ sách (0)";
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnAddToCart);
            this.panelButtons.Controls.Add(this.btnRemoveFromCart);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 50);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(20);
            this.panelButtons.Size = new System.Drawing.Size(408, 70);
            this.panelButtons.TabIndex = 1;
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.Location = new System.Drawing.Point(40, 15);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(140, 40);
            this.btnAddToCart.TabIndex = 0;
            this.btnAddToCart.Text = ">> Thêm";
            this.btnAddToCart.UseVisualStyleBackColor = true;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // btnRemoveFromCart
            // 
            this.btnRemoveFromCart.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnRemoveFromCart.Location = new System.Drawing.Point(210, 15);
            this.btnRemoveFromCart.Name = "btnRemoveFromCart";
            this.btnRemoveFromCart.Size = new System.Drawing.Size(140, 40);
            this.btnRemoveFromCart.TabIndex = 1;
            this.btnRemoveFromCart.Text = "<< Xóa";
            this.btnRemoveFromCart.UseVisualStyleBackColor = true;
            this.btnRemoveFromCart.Click += new System.EventHandler(this.btnRemoveFromCart_Click);
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.Location = new System.Drawing.Point(12, 130);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowTemplate.Height = 30;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(384, 326);
            this.dgvCart.TabIndex = 2;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelBottom.Controls.Add(this.btnCreateBorrow);
            this.panelBottom.Controls.Add(this.btnCancel);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 660);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1200, 90);
            this.panelBottom.TabIndex = 3;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCancel.Location = new System.Drawing.Point(1050, 25);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 45);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy bỏ";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnCreateBorrow
            // 
            this.btnCreateBorrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this.btnCreateBorrow.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateBorrow.ForeColor = System.Drawing.Color.White;
            this.btnCreateBorrow.Location = new System.Drawing.Point(880, 25);
            this.btnCreateBorrow.Name = "btnCreateBorrow";
            this.btnCreateBorrow.Size = new System.Drawing.Size(160, 45);
            this.btnCreateBorrow.TabIndex = 0;
            this.btnCreateBorrow.Text = "Tạo phiếu mượn";
            this.btnCreateBorrow.UseVisualStyleBackColor = false;
            this.btnCreateBorrow.Click += new System.EventHandler(this.btnCreateBorrow_Click);


            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.groupInfo);
            this.Controls.Add(this.panelBottom);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Lập phiếu mượn sách";
            this.Load += new EventHandler(BorrowBookForm_Load);

            this.groupInfo.ResumeLayout(false); this.groupInfo.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit(); this.splitContainer1.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false); this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailable)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelCartHeader.ResumeLayout(false); this.panelCartHeader.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupInfo;
        private System.Windows.Forms.Label lblMember;
        private System.Windows.Forms.ComboBox cboMember;
        private System.Windows.Forms.Label lblBorrowDate;
        private System.Windows.Forms.DateTimePicker dtpBorrowDate;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearchBook;
        private System.Windows.Forms.DataGridView dgvAvailable;
        private System.Windows.Forms.Panel panelCartHeader;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Label lblCartCount;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Button btnRemoveFromCart;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCreateBorrow;
    }
}