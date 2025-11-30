namespace quanlythuvien.GUI
{
    // ReturnConfirmForm.Designer.cs
    partial class ReturnModal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new Panel();
            this.labelTitle = new Label();
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.lblLoanId = new Label();
            this.lblMemberId = new Label();
            this.lblMemberName = new Label();
            this.lblLoanDate = new Label();
            this.lblDueDate = new Label();
            this.lblBookCount = new Label();
            this.lblOverdue = new Label();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.label6 = new Label();
            this.label7 = new Label();
            this.dgvBooks = new DataGridView();
            this.panelBottom = new Panel();
            this.btnCancel = new Button();
            this.btnConfirm = new Button();

            this.panelTop.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.ClientSize = new Size(700, 620);
            this.Font = new Font("Segoe UI", 10F);

            // panelTop
            this.panelTop.BackColor = Color.FromArgb(0, 123, 255);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 50;
            this.panelTop.Controls.Add(this.labelTitle);

            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitle.ForeColor = Color.White;
            this.labelTitle.Location = new Point(20, 12);
            this.labelTitle.Text = "XÁC NHẬN TRẢ SÁCH";

            // tableLayoutPanel1 - Thông tin phiếu
            this.tableLayoutPanel1.Dock = DockStyle.Top;
            this.tableLayoutPanel1.Height = 180;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.Padding = new Padding(20, 15, 20, 10);
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            // Dòng 1
            this.label1.Text = "Mã phiếu mượn:"; this.label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label2.Text = "Mã độc giả:"; this.label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblLoanId, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblMemberId, 3, 0);

            // Dòng 2
            this.label3.Text = "Họ tên độc giả:"; this.label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblMemberName, 1, 1);

            // Dòng 3
            this.label4.Text = "Ngày mượn:"; this.label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label5.Text = "Hạn trả:"; this.label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblLoanDate, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label5, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblDueDate, 3, 2);

            // Dòng 4
            this.label6.Text = "Số sách mượn:"; this.label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label7.Text = "Tình trạng:"; this.label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblBookCount, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label7, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblOverdue, 3, 3);

            // dgvBooks
            this.dgvBooks.Dock = DockStyle.Fill;
            this.dgvBooks.Margin = new Padding(20, 10, 20, 10);

            // panelBottom
            this.panelBottom.Dock = DockStyle.Bottom;
            this.panelBottom.Height = 70;
            this.panelBottom.Controls.Add(this.btnConfirm);
            this.panelBottom.Controls.Add(this.btnCancel);

            this.btnConfirm.Text = "Đồng ý trả sách";
            this.btnConfirm.BackColor = Color.FromArgb(40, 167, 69);
            this.btnConfirm.ForeColor = Color.White;
            this.btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnConfirm.Size = new Size(160, 40);
            this.btnConfirm.Location = new Point(400, 15);
            this.btnConfirm.Click += btnConfirm_Click;

            this.btnCancel.Text = "Hủy bỏ";
            this.btnCancel.BackColor = Color.FromArgb(220, 53, 69);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancel.Size = new Size(120, 40);
            this.btnCancel.Location = new Point(570, 15);
            this.btnCancel.Click += btnCancel_Click;

            // Thêm controls vào form
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);

            this.panelTop.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Panel panelTop;
        private Label labelTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblLoanId, lblMemberId, lblMemberName, lblLoanDate, lblDueDate, lblBookCount, lblOverdue;
        private Label label1, label2, label3, label4, label5, label6, label7;
        private DataGridView dgvBooks;
        private Panel panelBottom;
        private Button btnConfirm;
        private Button btnCancel;
    }
}