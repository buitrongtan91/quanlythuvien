using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace quanlythuvien.GUI
{
    public partial class PublisherForm : Form
    {
        public PublisherForm()
        {
            InitializeComponent();
            this.Text = "Quản lý nhà xuất bản";
        }

        private void PublisherForm_Load(object sender, EventArgs e)
        {
            LoadPublisherData();
            CustomizeDataGridView();
        }

        private void LoadPublisherData()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaNXB", typeof(string));
            dt.Columns.Add("TenNXB", typeof(string));
            dt.Columns.Add("DiaChi", typeof(string));
            dt.Columns.Add("DienThoai", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Website", typeof(string));
            dt.Columns.Add("NamThanhLap", typeof(int));
            dt.Columns.Add("GhiChu", typeof(string));

            dt.Rows.Add("NXB001", "Nhà xuất bản Giáo dục Việt Nam", "81 Trần Hưng Đạo, Hà Nội", "024 3822 1234", "contact@giaoduc.vn", "giaoduc.vn", 1957, "Chuyên sách giáo khoa");
            dt.Rows.Add("NXB002", "Nhà xuất bản Kim Đồng", "55 Quang Trung, Hà Nội", "024 3943 5286", "info@kimdong.com.vn", "kimdong.vn", 1957, "Sách thiếu nhi");
            dt.Rows.Add("NXB003", "Nhà xuất bản Trẻ", "161 Lý Chính Thắng, Q.3, TP.HCM", "028 3931 6295", "nxbtre@nxbtre.com.vn", "nxbtre.vn", 1977, "Sách văn học, tiểu thuyết");
            dt.Rows.Add("NXB004", "Nhà xuất bản Tổng hợp TP.HCM", "62 Nguyễn Thị Minh Khai, Q.1, TP.HCM", "028 3822 5077", "tonghop@tonghop.com", "tonghop.vn", 1976, "");
            dt.Rows.Add("NXB005", "Alpha Books", "Tầng 5, 76A Nguyễn Chí Thanh, Hà Nội", "024 3773 9999", "info@alphabooks.vn", "alphabooks.vn", 2005, "Sách kinh doanh, phát triển bản thân");

            dgvPublisher.DataSource = dt;
        }

        private void CustomizeDataGridView()
        {
            dgvPublisher.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPublisher.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPublisher.MultiSelect = false;
            dgvPublisher.ReadOnly = true;
            dgvPublisher.AllowUserToAddRows = false;
            dgvPublisher.RowHeadersVisible = false;
            dgvPublisher.BackgroundColor = Color.White;
            dgvPublisher.BorderStyle = BorderStyle.None;
            dgvPublisher.EnableHeadersVisualStyles = false;

            dgvPublisher.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            dgvPublisher.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPublisher.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvPublisher.ColumnHeadersHeight = 40;

            dgvPublisher.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvPublisher.DefaultCellStyle.SelectionForeColor = Color.White;

            // Đặt tên cột tiếng Việt
            dgvPublisher.Columns["MaNXB"].HeaderText = "Mã NXB";
            dgvPublisher.Columns["TenNXB"].HeaderText = "Tên nhà xuất bản";
            dgvPublisher.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dgvPublisher.Columns["DienThoai"].HeaderText = "Điện thoại";
            dgvPublisher.Columns["Email"].HeaderText = "Email";
            dgvPublisher.Columns["Website"].HeaderText = "Website";
            dgvPublisher.Columns["NamThanhLap"].HeaderText = "Năm thành lập";
            dgvPublisher.Columns["GhiChu"].HeaderText = "Ghi chú";

            // Căn giữa cột năm
            dgvPublisher.Columns["NamThanhLap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mở form thêm nhà xuất bản mới...", "Thêm NXB", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPublisher.SelectedRows.Count > 0)
            {
                string tenNXB = dgvPublisher.SelectedRows[0].Cells["TenNXB"].Value.ToString();
                MessageBox.Show($"Chỉnh sửa thông tin: {tenNXB}", "Sửa NXB");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhà xuất bản để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPublisher.SelectedRows.Count > 0)
            {
                string tenNXB = dgvPublisher.SelectedRows[0].Cells["TenNXB"].Value.ToString();
                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa nhà xuất bản:\n{tenNXB}?\n\nLưu ý: Các sách thuộc NXB này sẽ bị ảnh hưởng!",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    dgvPublisher.Rows.RemoveAt(dgvPublisher.SelectedRows[0].Index);
                    MessageBox.Show("Đã xóa nhà xuất bản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPublisherData();
            txtSearch.Clear();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvPublisher.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Format(
                    "TenNXB LIKE '%{0}%' OR MaNXB LIKE '%{0}%' OR DienThoai LIKE '%{0}%' OR Email LIKE '%{0}%'",
                    txtSearch.Text.Replace("'", "''"));
            }
        }
    }
}