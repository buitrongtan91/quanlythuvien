using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace quanlythuvien.GUI
{
    public partial class MembersForm : Form
    {
        public MembersForm()
        {
            InitializeComponent();
            this.Text = "Quản lý độc giả";
        }

        private void MembersForm_Load(object sender, EventArgs e)
        {
            LoadData();
            CustomizeDataGridView();
        }

        private void LoadData()
        {
            // Dữ liệu mẫu – sau này thay bằng SQL
            var dt = new DataTable();
            dt.Columns.Add("MaDG", typeof(string));
            dt.Columns.Add("HoTen", typeof(string));
            dt.Columns.Add("GioiTinh", typeof(string));
            dt.Columns.Add("NgaySinh", typeof(DateTime));
            dt.Columns.Add("Lop", typeof(string));
            dt.Columns.Add("Khoa", typeof(string));
            dt.Columns.Add("SoDienThoai", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("NgayDangKy", typeof(DateTime));
            dt.Columns.Add("TinhTrang", typeof(string));

            dt.Rows.Add("DG001", "Nguyễn Văn An", "Nam", new DateTime(2003, 5, 15), "21CNTT1", "Công nghệ thông tin", "0901234567", "an@gmail.com", DateTime.Today.AddMonths(-12), "Hoạt động");
            dt.Rows.Add("DG002", "Trần Thị Bình", "Nữ", new DateTime(2004, 8, 22), "21KTPM2", "Kỹ thuật phần mềm", "0912345678", "binh@yahoo.com", DateTime.Today.AddMonths(-8), "Hoạt động");
            dt.Rows.Add("DG003", "Lê Văn Cường", "Nam", new DateTime(2002, 11, 10), "20QTKD", "Quản trị kinh doanh", "0923456789", "cuong@gmail.com", DateTime.Today.AddMonths(-24), "Khóa tạm thời");
            dt.Rows.Add("DG004", "Phạm Hồng Đào", "Nữ", new DateTime(2003, 3, 5), "21DTVT", "Điện tử viễn thông", "0934567890", "dao@gmail.com", DateTime.Today.AddMonths(-6), "Hoạt động");

            dgvMembers.DataSource = dt;
        }

        private void CustomizeDataGridView()
        {
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.MultiSelect = false;
            dgvMembers.ReadOnly = true;
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.RowHeadersVisible = false;
            dgvMembers.BackgroundColor = Color.White;
            dgvMembers.BorderStyle = BorderStyle.None;
            dgvMembers.EnableHeadersVisualStyles = false;

            dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMembers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvMembers.ColumnHeadersHeight = 40;

            dgvMembers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvMembers.DefaultCellStyle.SelectionForeColor = Color.White;

            // Đổi tên cột tiếng Việt
            dgvMembers.Columns["MaDG"].HeaderText = "Mã độc giả";
            dgvMembers.Columns["HoTen"].HeaderText = "Họ và tên";
            dgvMembers.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvMembers.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvMembers.Columns["Lop"].HeaderText = "Lớp";
            dgvMembers.Columns["Khoa"].HeaderText = "Khoa";
            dgvMembers.Columns["SoDienThoai"].HeaderText = "Điện thoại";
            dgvMembers.Columns["Email"].HeaderText = "Email";
            dgvMembers.Columns["NgayDangKy"].HeaderText = "Ngày đăng ký";
            dgvMembers.Columns["TinhTrang"].HeaderText = "Tình trạng";

            // Định dạng ngày tháng
            dgvMembers.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvMembers.Columns["NgayDangKy"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mở form thêm độc giả mới...", "Thêm độc giả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count > 0)
            {
                string hoTen = dgvMembers.SelectedRows[0].Cells["HoTen"].Value.ToString();
                MessageBox.Show($"Chỉnh sửa thông tin độc giả: {hoTen}", "Sửa độc giả");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một độc giả để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa độc giả này?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dgvMembers.Rows.RemoveAt(dgvMembers.SelectedRows[0].Index);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn độc giả để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            txtSearch.Clear();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvMembers.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Format(
                    "HoTen LIKE '%{0}%' OR MaDG LIKE '%{0}%' OR SoDienThoai LIKE '%{0}%' OR Email LIKE '%{0}%'",
                    txtSearch.Text.Replace("'", "''"));
            }
        }
    }
}