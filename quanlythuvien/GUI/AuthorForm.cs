using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace quanlythuvien.GUI
{
    public partial class AuthorForm : Form
    {
        public AuthorForm()
        {
            InitializeComponent();
            this.Text = "Quản lý tác giả";
        }

        private void AuthorForm_Load(object sender, EventArgs e)
        {
            LoadAuthorData();
            CustomizeDataGridView();
        }

        private void LoadAuthorData()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaTacGia", typeof(string));
            dt.Columns.Add("HoTen", typeof(string));
            dt.Columns.Add("TenKhac", typeof(string));     // bút danh, nghệ danh
            dt.Columns.Add("NgaySinh", typeof(DateTime));
            dt.Columns.Add("NgayMat", typeof(string));
            dt.Columns.Add("QuocTich", typeof(string));
            dt.Columns.Add("GioiTinh", typeof(string));
            dt.Columns.Add("SoLuongSach", typeof(int));
            dt.Columns.Add("TieuSu", typeof(string));

            dt.Rows.Add("TG001", "Nguyễn Nhật Ánh", "Chú Bé Rắc Rối", new DateTime(1955, 5, 7), null, "Việt Nam", "Nam", 78, "Nhà văn nổi tiếng với sách thiếu nhi và tuổi thơ.");
            dt.Rows.Add("TG002", "Tô Hoài", "", new DateTime(1920, 9, 27), new DateTime(2014, 7, 6), "Việt Nam", "Nam", 45, "Tác giả Dế Mèn phiêu lưu ký.");
            dt.Rows.Add("TG003", "J.K. Rowling", "Robert Galbraith", new DateTime(1965, 7, 31), null, "Anh", "Nữ", 25, "Tác giả bộ truyện Harry Potter nổi tiếng thế giới.");
            dt.Rows.Add("TG004", "Haruki Murakami", "", new DateTime(1949, 1, 12), null, "Nhật Bản", "Nam", 38, "Tiểu thuyết gia Nhật Bản nổi bật với phong cách siêu thực.");
            dt.Rows.Add("TG005", "Nguyễn Du", "", new DateTime(1765, 1, 3), new DateTime(1820, 9, 16), "Việt Nam", "Nam", 12, "Đại thi hào dân tộc, tác giả Truyện Kiều.");
            dt.Rows.Add("TG006", "Yuval Noah Harari", "", new DateTime(1976, 2, 24), null, "Israel", "Nam", 8, "Sử gia và tác giả sách khoa học phổ thông nổi tiếng.");

            dgvAuthor.DataSource = dt;
        }

        private void CustomizeDataGridView()
        {
            dgvAuthor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAuthor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuthor.MultiSelect = false;
            dgvAuthor.ReadOnly = true;
            dgvAuthor.AllowUserToAddRows = false;
            dgvAuthor.RowHeadersVisible = false;
            dgvAuthor.BackgroundColor = Color.White;
            dgvAuthor.BorderStyle = BorderStyle.None;
            dgvAuthor.EnableHeadersVisualStyles = false;
            dgvAuthor.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            dgvAuthor.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            dgvAuthor.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAuthor.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvAuthor.ColumnHeadersHeight = 40;

            dgvAuthor.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvAuthor.DefaultCellStyle.SelectionForeColor = Color.White;

            // Đặt tên cột tiếng Việt
            dgvAuthor.Columns["MaTacGia"].HeaderText = "Mã tác giả";
            dgvAuthor.Columns["HoTen"].HeaderText = "Họ và tên";
            dgvAuthor.Columns["TenKhac"].HeaderText = "Bút danh";
            dgvAuthor.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvAuthor.Columns["NgayMat"].HeaderText = "Ngày mất";
            dgvAuthor.Columns["QuocTich"].HeaderText = "Quốc tịch";
            dgvAuthor.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvAuthor.Columns["SoLuongSach"].HeaderText = "Số sách";
            dgvAuthor.Columns["TieuSu"].HeaderText = "Tiểu sử";

            // Định dạng ngày
            dgvAuthor.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvAuthor.Columns["NgayMat"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvAuthor.Columns["NgayMat"].DefaultCellStyle.NullValue = "Còn sống";

            // Căn giữa
            dgvAuthor.Columns["SoLuongSach"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAuthor.Columns["GioiTinh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAuthor.Columns["QuocTich"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Tooltip cho tiểu sử dài
            dgvAuthor.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == dgvAuthor.Columns["TieuSu"].Index)
                {
                    var value = dgvAuthor[e.ColumnIndex, e.RowIndex].Value?.ToString();
                    if (!string.IsNullOrEmpty(value) && value.Length > 40)
                        toolTip.Show(value, dgvAuthor, dgvAuthor.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true).Location + new Size(15, 15), 4000);
                }
            };
            dgvAuthor.CellMouseLeave += (s, e) => toolTip.Hide(dgvAuthor);
        }

        private ToolTip toolTip = new ToolTip();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mở form thêm tác giả mới...", "Thêm tác giả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAuthor.SelectedRows.Count > 0)
            {
                string hoTen = dgvAuthor.SelectedRows[0].Cells["HoTen"].Value.ToString();
                MessageBox.Show($"Chỉnh sửa thông tin tác giả: {hoTen}", "Sửa tác giả");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một tác giả để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAuthor.SelectedRows.Count > 0)
            {
                string hoTen = dgvAuthor.SelectedRows[0].Cells["HoTen"].Value.ToString();
                int soSach = Convert.ToInt32(dgvAuthor.SelectedRows[0].Cells["SoLuongSach"].Value);

                if (soSach > 0)
                {
                    MessageBox.Show($"Không thể xóa tác giả \"{hoTen}\" vì đang có {soSach} cuốn sách liên quan!",
                        "Lỗi xóa", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (MessageBox.Show($"Xóa tác giả:\n{hoTen}\n\nBạn có chắc chắn?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    dgvAuthor.Rows.RemoveAt(dgvAuthor.SelectedRows[0].Index);
                    MessageBox.Show("Xóa thành công!", "Thành công");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tác giả để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAuthorData();
            txtSearch.Clear();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvAuthor.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Format(
                    "HoTen LIKE '%{0}%' OR TenKhac LIKE '%{0}%' OR MaTacGia LIKE '%{0}%' OR QuocTich LIKE '%{0}%'",
                    txtSearch.Text.Replace("'", "''"));
            }
        }
    }
}