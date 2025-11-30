using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace quanlythuvien.GUI
{
    public partial class FineForm : Form
    {
        public FineForm()
        {
            InitializeComponent();
            this.Text = "Quản lý phiếu phạt";
        }

        private void FineForm_Load(object sender, EventArgs e)
        {
            LoadFineData();
            CustomizeDataGridView();
        }

        private void LoadFineData()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaPhieuPhat", typeof(string));
            dt.Columns.Add("MaPhieuMuon", typeof(string));
            dt.Columns.Add("MaDG", typeof(string));
            dt.Columns.Add("HoTen", typeof(string));
            dt.Columns.Add("MaSach", typeof(string));
            dt.Columns.Add("TenSach", typeof(string));
            dt.Columns.Add("NgayPhat", typeof(DateTime));
            dt.Columns.Add("SoNgayTre", typeof(int));
            dt.Columns.Add("SoTienPhat", typeof(decimal));
            dt.Columns.Add("LyDo", typeof(string));
            dt.Columns.Add("DaThu", typeof(bool));
            dt.Columns.Add("GhiChu", typeof(string));

            dt.Rows.Add("PP001", "PM003", "DG001", "Nguyễn Văn An", "S003", "Văn học Việt Nam",
                new DateTime(2025, 11, 28), 23, 115000, "Trả sách quá hạn", false, "Chưa thu tiền");

            dt.Rows.Add("PP002", "PM001", "DG002", "Trần Thị Bình", "S001", "Lập trình C# Cơ bản",
                new DateTime(2025, 11, 20), 5, 25000, "Trả sách quá hạn", true, "Đã thu tiền mặt");

            dt.Rows.Add("PP003", "PM005", "DG004", "Phạm Hồng Đào", "S004", "Tiếng Anh giao tiếp",
                new DateTime(2025, 11, 15), 42, 210000, "Làm mất sách", false, "Đang xử lý bồi thường");

            dt.Rows.Add("PP004", "PM002", "DG001", "Nguyễn Văn An", "S002", "Toán cao cấp",
                new DateTime(2025, 10, 30), 10, 50000, "Trả sách quá hạn", true, "Chuyển khoản");

            dgvFine.DataSource = dt;
        }

        private void CustomizeDataGridView()
        {
            dgvFine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFine.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFine.MultiSelect = false;
            dgvFine.ReadOnly = true;
            dgvFine.AllowUserToAddRows = false;
            dgvFine.RowHeadersVisible = false;
            dgvFine.BackgroundColor = Color.White;
            dgvFine.BorderStyle = BorderStyle.None;
            dgvFine.EnableHeadersVisualStyles = false;
            dgvFine.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            dgvFine.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            dgvFine.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFine.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvFine.ColumnHeadersHeight = 40;
            dgvFine.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvFine.DefaultCellStyle.SelectionForeColor = Color.White;

            // Tên cột
            dgvFine.Columns["MaPhieuPhat"].HeaderText = "Mã phiếu phạt";
            dgvFine.Columns["MaPhieuMuon"].HeaderText = "Phiếu mượn";
            dgvFine.Columns["MaDG"].HeaderText = "Mã ĐG";
            dgvFine.Columns["HoTen"].HeaderText = "Họ tên";
            dgvFine.Columns["MaSach"].HeaderText = "Mã sách";
            dgvFine.Columns["TenSach"].HeaderText = "Tên sách";
            dgvFine.Columns["NgayPhat"].HeaderText = "Ngày phạt";
            dgvFine.Columns["SoNgayTre"].HeaderText = "Số ngày trễ";
            dgvFine.Columns["SoTienPhat"].HeaderText = "Số tiền phạt";
            dgvFine.Columns["LyDo"].HeaderText = "Lý do";
            dgvFine.Columns["DaThu"].HeaderText = "Đã thu";
            dgvFine.Columns["GhiChu"].HeaderText = "Ghi chú";

            // Định dạng ngày
            dgvFine.Columns["NgayPhat"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvFine.Columns["SoTienPhat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // CHỈ DÙNG 1 ĐOẠN CellFormatting DUY NHẤT NÀY
            dgvFine.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;

                var grid = s as DataGridView;

                // 1. Định dạng tiền
                if (e.ColumnIndex == grid.Columns["SoTienPhat"].Index && e.Value != null && e.Value != DBNull.Value)
                {
                    if (decimal.TryParse(e.Value.ToString(), out decimal money))
                    {
                        e.Value = money.ToString("N0");
                        e.FormattingApplied = true;
                    }
                }

                // 2. Định dạng cột Đã thu
                if (e.ColumnIndex == grid.Columns["DaThu"].Index && e.Value != null)
                {
                    bool daThu = Convert.ToBoolean(e.Value);
                    e.Value = daThu ? "Đã thu" : "Chưa thu";
                    e.CellStyle.ForeColor = daThu ? Color.Green : Color.Red;
                    e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    e.FormattingApplied = true;
                }
            };

            // Bắt mọi lỗi format (đề phòng)
            dgvFine.DataError += (s, e) => { e.ThrowException = false; e.Cancel = true; };
        }

        private void btnAddFine_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mở form tạo phiếu phạt mới...", "Tạo phiếu phạt", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMarkPaid_Click(object sender, EventArgs e)
        {
            if (dgvFine.SelectedRows.Count > 0)
            {
                var row = dgvFine.SelectedRows[0];
                if (!(bool)row.Cells["DaThu"].Value)
                {
                    row.Cells["DaThu"].Value = true;
                    row.Cells["GhiChu"].Value = "Đã thu tiền ngày " + DateTime.Today.ToString("dd/MM/yyyy");
                    MessageBox.Show("Đã ghi nhận thu tiền phạt thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Phiếu phạt này đã được thu tiền rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFineData();
            txtSearch.Clear();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvFine.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Format(
                    "HoTen LIKE '%{0}%' OR MaPhieuPhat LIKE '%{0}%' OR MaDG LIKE '%{0}%' OR TenSach LIKE '%{0}%'",
                    txtSearch.Text.Replace("'", "''"));
            }
        }
    }
}