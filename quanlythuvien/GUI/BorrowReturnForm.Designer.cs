namespace quanlythuvien.GUI;

partial class BorrowReturnForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.splitContainer1 = new System.Windows.Forms.SplitContainer();
        this.dgvLoanDetails = new System.Windows.Forms.DataGridView();
        this.panelTop = new System.Windows.Forms.Panel();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.btnReturn = new System.Windows.Forms.Button();
        this.btnBorrow = new System.Windows.Forms.Button();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.label1 = new System.Windows.Forms.Label();
        this.dgvBorrow = new System.Windows.Forms.DataGridView();

        this.panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvBorrow)).BeginInit();
        this.SuspendLayout();

        this.panelTop.BackColor = System.Drawing.Color.White;
        this.panelTop.Controls.Add(this.btnRefresh);
        this.panelTop.Controls.Add(this.btnReturn);
        this.panelTop.Controls.Add(this.btnBorrow);
        this.panelTop.Controls.Add(this.txtSearch);
        this.panelTop.Controls.Add(this.label1);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 0);
        this.panelTop.Name = "panelTop";
        this.panelTop.Size = new System.Drawing.Size(1060, 80);
        this.panelTop.TabIndex = 0;

        this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
        this.btnRefresh.FlatAppearance.BorderSize = 0;
        this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRefresh.ForeColor = System.Drawing.Color.White;
        this.btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnRefresh.Location = new Point(920, 20);
        this.btnRefresh.Size = new Size(120, 40);
        this.btnRefresh.Text = "Làm mới";
        this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);

        this.btnReturn.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
        this.btnReturn.FlatAppearance.BorderSize = 0;
        this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnReturn.ForeColor = System.Drawing.Color.White;
        this.btnReturn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnReturn.Location = new Point(790, 20);
        this.btnReturn.Size = new Size(120, 40);
        this.btnReturn.Text = "Trả sách";
        this.btnReturn.Click += new EventHandler(this.btnReturn_Click);

        this.btnBorrow.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
        this.btnBorrow.FlatAppearance.BorderSize = 0;
        this.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBorrow.ForeColor = System.Drawing.Color.White;
        this.btnBorrow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnBorrow.Location = new Point(660, 20);
        this.btnBorrow.Size = new Size(120, 40);
        this.btnBorrow.Text = "Mượn sách";
        this.btnBorrow.Click += new EventHandler(this.btnBorrow_Click);

        this.txtSearch.Font = new Font("Segoe UI", 11F);
        this.txtSearch.Location = new Point(120, 25);
        this.txtSearch.Size = new Size(300, 30);
        this.txtSearch.PlaceholderText = "Tìm phiếu, độc giả, sách...";
        this.txtSearch.TextChanged += new EventHandler(this.txtSearch_TextChanged);

        this.label1.AutoSize = true;
        this.label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.label1.Location = new Point(20, 28);
        this.label1.Text = "Tìm kiếm:";

        // === splitContainer1 ===
        this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitContainer1.Location = new System.Drawing.Point(0, 80);
        this.splitContainer1.Name = "splitContainer1";
        this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
        this.splitContainer1.SplitterDistance = 400;
        this.splitContainer1.TabIndex = 2;

        // Panel 1: Danh sách phiếu mượn
        this.splitContainer1.Panel1.Controls.Add(this.dgvBorrow);

        // Panel 2: Chi tiết sách trong phiếu
        this.splitContainer1.Panel2.Controls.Add(this.dgvLoanDetails);

        // === dgvBorrow (giữ nguyên nhưng bỏ Dock = Fill) ===
        this.dgvBorrow.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvBorrow.Location = new System.Drawing.Point(0, 0);
        this.dgvBorrow.Size = new System.Drawing.Size(1060, 400);

        // === dgvLoanDetails ===
        this.dgvLoanDetails.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvLoanDetails.Location = new System.Drawing.Point(0, 0);
        this.dgvLoanDetails.Name = "dgvLoanDetails";
        this.dgvLoanDetails.Size = new System.Drawing.Size(1060, 260);
        this.dgvLoanDetails.TabIndex = 0;
        this.dgvLoanDetails.ReadOnly = true;
        this.dgvLoanDetails.AllowUserToAddRows = false;
        this.dgvLoanDetails.RowHeadersVisible = false;
        this.dgvLoanDetails.BackgroundColor = Color.White;
        this.dgvLoanDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvLoanDetails.MultiSelect = false;

        this.AutoScaleDimensions = new SizeF(8F, 16F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1060, 740);
        this.Controls.Add(this.splitContainer1);
        this.Controls.Add(this.panelTop);
        this.Font = new Font("Segoe UI", 9F);
        this.Name = "BorrowReturnForm";
        this.Load += new EventHandler(this.BorrowReturnForm_Load);

        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvBorrow)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Button btnBorrow;
    private System.Windows.Forms.Button btnReturn;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.DataGridView dgvBorrow;
    private System.Windows.Forms.DataGridView dgvLoanDetails;
    private System.Windows.Forms.SplitContainer splitContainer1;
}
