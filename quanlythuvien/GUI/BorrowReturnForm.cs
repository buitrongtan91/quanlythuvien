using quanlythuvien.BUS;
using quanlythuvien.Entities;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanlythuvien.GUI
{
    public partial class BorrowReturnForm : Form
    {
        private readonly LoanBUS _loanBus;
        private List<Loan> _currentLoans;

        public BorrowReturnForm(LoanBUS loanBus)
        {
            InitializeComponent();
            _loanBus = loanBus;
            this.Text = "Mượn - Trả sách";

            this.dgvBorrow.SelectionChanged += dgvBorrow_SelectionChanged;
        }

        private async void BorrowReturnForm_Load(object sender, EventArgs e)
        {
            await LoadLoanListAsync();
            CustomizeDataGridView();
        }

        private async Task LoadLoanListAsync()
        {
            try
            {
                // Tự động cập nhật trạng thái quá hạn + lấy danh sách
                _currentLoans = await _loanBus.GetAllLoansAsync();

                var dt = new DataTable();
                dt.Columns.Add("MaPhieu", typeof(int));
                dt.Columns.Add("MaDocGia", typeof(int));
                dt.Columns.Add("HoTen", typeof(string));
                dt.Columns.Add("SoLuongSach", typeof(int));
                dt.Columns.Add("NgayMuon", typeof(DateTime));
                dt.Columns.Add("HanTra", typeof(DateTime));
                dt.Columns.Add("TinhTrang", typeof(string));
                dt.Columns.Add("GhiChu", typeof(string));

                foreach (var loan in _currentLoans)
                {
                    string hoTen = loan.Member?.Name ?? "Chưa có độc giả";
                    int soLuongSach = loan.LoanDetails?.Count ?? 0;
                    string status = loan.Status ?? "Đang mượn";

                    string ghiChu = "";
                    if (status == "Quá hạn")
                    {
                        int ngayQuaHan = (DateTime.Today - loan.DueDate).Days;
                        ghiChu = $"Quá hạn {ngayQuaHan} ngày";
                    }
                    else if (status == "Đã trả")
                    {
                        ghiChu = "Đã trả";
                    }
                    else
                    {
                        ghiChu = "Đang mượn";
                    }

                    dt.Rows.Add(
                        loan.LoanId,
                        loan.MemberId,
                        hoTen,
                        soLuongSach,
                        loan.LoanDate,
                        loan.DueDate,
                        status,
                        ghiChu
                    );
                }

                dgvBorrow.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CustomizeDataGridView()
        {
            dgvBorrow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrow.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrow.MultiSelect = false;
            dgvBorrow.ReadOnly = true;
            dgvBorrow.AllowUserToAddRows = false;
            dgvBorrow.RowHeadersVisible = false;
            dgvBorrow.BackgroundColor = Color.White;

            // Header
            dgvBorrow.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            dgvBorrow.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBorrow.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvBorrow.ColumnHeadersHeight = 40;

            // Selection
            dgvBorrow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvBorrow.DefaultCellStyle.SelectionForeColor = Color.White;

            // Đặt tên cột tiếng Việt
            dgvBorrow.Columns["MaPhieu"].HeaderText = "Mã phiếu";
            dgvBorrow.Columns["MaDocGia"].HeaderText = "Mã độc giả";
            dgvBorrow.Columns["HoTen"].HeaderText = "Họ tên";
            dgvBorrow.Columns["SoLuongSach"].HeaderText = "Số sách";
            dgvBorrow.Columns["NgayMuon"].HeaderText = "Ngày mượn";
            dgvBorrow.Columns["HanTra"].HeaderText = "Hạn trả";
            dgvBorrow.Columns["TinhTrang"].HeaderText = "Trạng thái";
            dgvBorrow.Columns["GhiChu"].HeaderText = "Ghi chú";

            // Format ngày
            dgvBorrow.Columns["NgayMuon"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvBorrow.Columns["HanTra"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // Tô màu dòng theo trạng thái
            dgvBorrow.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvBorrow.Rows[e.RowIndex];
                var statusCell = row.Cells["TinhTrang"];
                if (statusCell.Value == null) return;

                string status = statusCell.Value.ToString();

                if (status == "Quá hạn")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 205, 210); // đỏ nhạt
                else if (status == "Đã trả")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(212, 237, 218); // xanh nhạt
                else if (status == "Đang mượn")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 224); // vàng nhạt
            };
        }

        private async void dgvBorrow_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBorrow.SelectedRows.Count == 0)
            {
                dgvLoanDetails.DataSource = null;
                return;
            }

            int loanId = (int)dgvBorrow.SelectedRows[0].Cells["MaPhieu"].Value;

            await LoadLoanDetailsAsync(loanId);
        }

        private async Task LoadLoanDetailsAsync(int loanId)
        {
            try
            {
                var loan = _currentLoans.FirstOrDefault(l => l.LoanId == loanId);
                if (loan == null || loan.LoanDetails == null)
                {
                    dgvLoanDetails.DataSource = null;
                    return;
                }

                var dt = new DataTable();
                dt.Columns.Add("MaSach", typeof(int));
                dt.Columns.Add("TenSach", typeof(string));
                dt.Columns.Add("TacGia", typeof(string));
                dt.Columns.Add("TheLoai", typeof(string));
                dt.Columns.Add("NamXuatBan", typeof(int));

                foreach (var detail in loan.LoanDetails)
                {
                    var book = detail.Book;
                    dt.Rows.Add(
                        book?.BookId ?? 0,
                        book?.Title ?? "Không xác định",
                        book?.Author?.Name ?? "Không rõ",
                        book?.Category?.Name ?? "Không rõ",
                        book?.PublicationYear
                    );
                }

                dgvLoanDetails.DataSource = dt;

                // Tùy chỉnh cột chi tiết
                if (dgvLoanDetails.Columns["MaSach"] != null)
                {
                    dgvLoanDetails.Columns["MaSach"].HeaderText = "Mã sách";
                    dgvLoanDetails.Columns["TenSach"].HeaderText = "Tên sách";
                    dgvLoanDetails.Columns["TacGia"].HeaderText = "Tác giả";
                    dgvLoanDetails.Columns["TheLoai"].HeaderText = "Thể loại";
                    dgvLoanDetails.Columns["NamXuatBan"].HeaderText = "Năm XB";

                    dgvLoanDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Header style
                    dgvLoanDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 167, 69);
                    dgvLoanDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgvLoanDetails.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgvLoanDetails.EnableHeadersVisualStyles = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết sách: " + ex.Message);
                dgvLoanDetails.DataSource = null;
            }
        }
        private async void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvBorrow.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một phiếu mượn để trả!", "Thông báo", MessageBoxButtons.OK);
                return;
            }

            var row = dgvBorrow.SelectedRows[0];
            int loanId = (int)row.Cells["MaPhieu"].Value;
            string status = row.Cells["TinhTrang"].Value?.ToString() ?? "";

            // if (status != "Đang mượn")
            // {
            //     MessageBox.Show("Chỉ có thể trả sách khi trạng thái là 'Đang mượn'!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //     return;
            // }

            var loan = _currentLoans.FirstOrDefault(l => l.LoanId == loanId);
            if (loan == null)
            {
                MessageBox.Show("Không tìm thấy thông tin phiếu mượn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var confirmForm = new ReturnModal(loan))
            {
                if (confirmForm.ShowDialog() == DialogResult.OK && confirmForm.Confirmed)
                {
                    try
                    {
                        bool success = await _loanBus.ReturnBooksAsync(loanId);
                        if (success)
                        {
                            MessageBox.Show("Trả sách thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadLoanListAsync(); // Refresh danh sách
                            dgvLoanDetails.DataSource = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi trả sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadLoanListAsync();
            txtSearch.Clear();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvBorrow.DataSource is DataTable dt && !string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string filter = txtSearch.Text.Trim();
                dt.DefaultView.RowFilter = string.Format(
                    "HoTen LIKE '%{0}%' OR Convert(MaPhieu, 'System.String') LIKE '%{0}%' OR Convert(MaDocGia, 'System.String') LIKE '%{0}%'",
                    filter.Replace("'", "''"));
            }
            else
            {
                // dt.DefaultView.RowFilter = "";
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            // Sau này sẽ mở form tạo phiếu mượn
            MessageBox.Show("Chức năng tạo phiếu mượn sẽ được triển khai sau!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Tương lai: Double click vào dòng → mở form chi tiết sách mượn trong phiếu
        private void dgvBorrow_DoubleClick(object sender, EventArgs e)
        {
            if (dgvBorrow.SelectedRows.Count > 0)
            {
                int loanId = (int)dgvBorrow.SelectedRows[0].Cells["MaPhieu"].Value;
                MessageBox.Show($"Sẽ mở chi tiết sách của phiếu mượn #{loanId} (chưa làm)", "Chi tiết phiếu");
                // Tương lai: mở form LoanDetailViewForm(loanId)
            }
        }
    }
}