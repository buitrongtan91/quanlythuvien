namespace quanlythuvien.GUI
{
    partial class FineForm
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnMarkPaid = new System.Windows.Forms.Button();
            this.btnAddFine = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvFine = new System.Windows.Forms.DataGridView();

            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFine)).BeginInit();
            this.SuspendLayout();

            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Controls.Add(this.btnMarkPaid);
            this.panelTop.Controls.Add(this.btnAddFine);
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

            this.btnMarkPaid.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnMarkPaid.FlatAppearance.BorderSize = 0;
            this.btnMarkPaid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkPaid.ForeColor = System.Drawing.Color.White;
            this.btnMarkPaid.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnMarkPaid.Location = new Point(790, 20);
            this.btnMarkPaid.Size = new Size(120, 40);
            this.btnMarkPaid.Text = "Ghi nhận đã thu";
            this.btnMarkPaid.Click += new EventHandler(this.btnMarkPaid_Click);

            this.btnAddFine.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnAddFine.FlatAppearance.BorderSize = 0;
            this.btnAddFine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFine.ForeColor = System.Drawing.Color.White;
            this.btnAddFine.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAddFine.Location = new Point(660, 20);
            this.btnAddFine.Size = new Size(120, 40);
            this.btnAddFine.Text = "Tạo phiếu phạt";
            this.btnAddFine.Click += new EventHandler(this.btnAddFine_Click);

            this.txtSearch.Font = new Font("Segoe UI", 11F);
            this.txtSearch.Location = new Point(120, 25);
            this.txtSearch.Size = new Size(300, 30);
            this.txtSearch.PlaceholderText = "Tìm độc giả, mã phiếu, sách...";
            this.txtSearch.TextChanged += new EventHandler(this.txtSearch_TextChanged);

            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.label1.Location = new Point(20, 28);
            this.label1.Text = "Tìm kiếm:";

            this.dgvFine.Dock = DockStyle.Fill;
            this.dgvFine.Location = new Point(0, 80);
            this.dgvFine.Name = "dgvFine";
            this.dgvFine.Size = new Size(1060, 660);
            this.dgvFine.TabIndex = 1;

            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1060, 740);
            this.Controls.Add(this.dgvFine);
            this.Controls.Add(this.panelTop);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "FineForm";
            this.Load += new EventHandler(this.FineForm_Load);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFine)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnAddFine;
        private System.Windows.Forms.Button btnMarkPaid;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvFine;
    }
}