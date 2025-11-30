using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace quanlythuvien.GUI
{
    public partial class StaffForm : Form
    {
        public StaffForm()
        {
            InitializeComponent();
            this.Text = "Quản lý nhân viên";
        }

        private void StaffForm_Load(object sender, EventArgs e)
        {
            LoadStaffData();
            CustomizeDataGridView();
        }

        private void LoadStaffData()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaNV", typeof(string));
            dt.Columns.Add("HoTen", typeof(string));
            dt.Columns.Add("GioiTinh", typeof(string));
            dt.Columns.Add("NgaySinh", typeof(DateTime));
            dt.Columns.Add("SoDienThoai", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("ChucVu", typeof(string));
            dt.Columns.Add("NgayVaoLam", typeof(DateTime));
            dt.Columns.Add("DiaChi", typeof(string));
            dt.Columns.Add("TinhTrang", typeof(string));

            dt.Rows.Add("NV001", "Trần Văn Minh", "Nam", new DateTime(1990, 4, 12), "0987654321", "minh@library.com", "Quản lý thư viện", new DateTime(2018, 6, 1), "Quận 1, TP.HCM", "Đang làm việc");
            dt.Rows.Add("NV002", "Lê Thị Hương", "Nữ", new DateTime(1995, 9, 25), "0912345678", "huong@library.com", "Thủ thư", new DateTime(2020, 3, 15), "Quận 3, TP.HCM", "Đang làm việc");
            dt.Rows.Add("NV003", "Nguyễn Hoàng Nam", "Nam", new DateTime(1988, 12, 5), "0909876543", "nam@library.com", "Thủ thư", new DateTime(2016, 11, 20), "Bình Thạnh, TP.HCM", "Nghỉ phép dài hạn");
            dt.Rows.Add("NV004", "Phạm Ngọc Lan", "Nữ", new DateTime(1998, 7, 18), "0934567890", "lan@library.com", "Nhân viên hỗ trợ", new DateTime(2023, 8, 10), "Quận 7, TP.HCM", "Đang làm việc");

            dgvStaff.DataSource = dt;
        }

        private void CustomizeDataGridView()
        {
            dgvStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStaff.MultiSelect = false;
            dgvStaff.ReadOnly = true;
            dgvStaff.AllowUserToAddRows = false;
            dgvStaff.RowHeadersVisible = false;
            dgvStaff.BackgroundColor = Color.White;
            dgvStaff.BorderStyle = BorderStyle.None;
            dgvStaff.EnableHeadersVisualStyles = false;

            dgvStaff.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            dgvStaff.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvStaff.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvStaff.ColumnHeadersHeight = 40;

            dgvStaff.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvStaff.DefaultCellStyle.SelectionForeColor = Color.White;

            // Đặt tên cột tiếng Việt
            dgvStaff.Columns["MaNV"].HeaderText = "Mã nhân viên";
            dgvStaff.Columns["HoTen"].HeaderText = "Họ và tên";
            dgvStaff.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvStaff.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvStaff.Columns["SoDienThoai"].HeaderText = "Điện thoại";
            dgvStaff.Columns["Email"].HeaderText = "Email";
            dgvStaff.Columns["ChucVu"].HeaderText = "Chức vụ";
            dgvStaff.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";
            dgvStaff.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dgvStaff.Columns["TinhTrang"].HeaderText = "Tình trạng";

            // Định dạng ngày
            dgvStaff.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvStaff.Columns["NgayVaoLam"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // Tô màu theo tình trạng
            dgvStaff.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvStaff.Rows[e.RowIndex].Cells["TinhTrang"].Value != null)
                {
                    string tt = dgvStaff.Rows[e.RowIndex].Cells["TinhTrang"].Value.ToString();
                    if (tt.Contains("Nghỉ") || tt.Contains("nghỉ"))
                        dgvStaff.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 230);
                }
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mở form thêm nhân viên mới...", "Thêm nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count > 0)
            {
                string hoTen = dgvStaff.SelectedRows[0].Cells["HoTen"].Value.ToString();
                MessageBox.Show($"Chỉnh sửa thông tin nhân viên: {hoTen}", "Sửa nhân viên");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Xóa nhân viên này sẽ không thể khôi phục. Bạn có chắc chắn?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dgvStaff.Rows.RemoveAt(dgvStaff.SelectedRows[0].Index);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStaffData();
            txtSearch.Clear();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvStaff.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Format(
                    "HoTen LIKE '%{0}%' OR MaNV LIKE '%{0}%' OR SoDienThoai LIKE '%{0}%' OR Email LIKE '%{0}%' OR ChucVu LIKE '%{0}%'",
                    txtSearch.Text.Replace("'", "''"));
            }
        }
    }
}