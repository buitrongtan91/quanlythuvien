// ReturnConfirmForm.cs
using quanlythuvien.Entities;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace quanlythuvien.GUI
{
    public partial class ReturnModal : Form
    {
        public bool Confirmed { get; private set; } = false;

        // Biến lưu phiếu mượn hiện tại (đã sửa lỗi)
        private readonly Loan _currentLoan;

        public ReturnModal(Loan loan)
        {
            InitializeComponent();
            _currentLoan = loan ?? throw new ArgumentNullException(nameof(loan));
            LoadLoanInfo(loan);
            this.Text = $"Xác nhận trả sách - Phiếu mượn #{loan.LoanId}";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void LoadLoanInfo(Loan loan)
        {
            lblLoanId.Text = loan.LoanId.ToString();
            lblMemberId.Text = loan.MemberId.ToString();
            lblMemberName.Text = loan.Member?.Name ?? "Chưa có thông tin";
            lblLoanDate.Text = loan.LoanDate.ToString("dd/MM/yyyy");
            lblDueDate.Text = loan.DueDate.ToString("dd/MM/yyyy");
            lblBookCount.Text = (loan.LoanDetails?.Count ?? 0).ToString();

            // Tính số ngày quá hạn
            if (DateTime.Today > loan.DueDate)
            {
                int overdueDays = (DateTime.Today - loan.DueDate).Days;
                lblOverdue.Text = $"Quá hạn {overdueDays} ngày";
                lblOverdue.ForeColor = Color.Red;
            }
            else
            {
                lblOverdue.Text = "Chưa quá hạn";
                lblOverdue.ForeColor = Color.Green;
            }

            // Load danh sách sách
            var dt = new DataTable();
            dt.Columns.Add("Mã sách", typeof(int));
            dt.Columns.Add("Tên sách", typeof(string));
            dt.Columns.Add("Tác giả", typeof(string));
            dt.Columns.Add("Thể loại", typeof(string));
            dt.Columns.Add("Năm XB", typeof(int));
            dt.Columns.Add("Tình trạng", typeof(string));

            foreach (var detail in loan.LoanDetails)
            {
                var book = detail.Book;
                dt.Rows.Add(
                    book.BookId,
                    book.Title ?? "Không rõ",
                    book.Author?.Name ?? "Không rõ",
                    book.Category?.Name ?? "Không rõ",
                    book.PublicationYear,
                    "Bình thường"
                );
            }

            dgvBooks.DataSource = dt;
            CustomizeGrid();
        }

        private void CustomizeGrid()
        {
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ReadOnly = false;
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvBooks.BackgroundColor = Color.White;

            // Thêm cột nút "Tạo phiếu phạt"
            if (!dgvBooks.Columns.Contains("BtnFine"))
            {
                var btnColumn = new DataGridViewButtonColumn
                {
                    Name = "BtnFine",
                    HeaderText = "Hành động",
                    Text = "Tạo phiếu phạt",
                    UseColumnTextForButtonValue = true,
                    Width = 110,
                    FlatStyle = FlatStyle.Flat
                };
                dgvBooks.Columns.Add(btnColumn);
            }

            // Cho phép sửa cột "Tình trạng"
            dgvBooks.Columns["Tình trạng"].ReadOnly = false;

            // Style header
            dgvBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 167, 69);
            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBooks.EnableHeadersVisualStyles = false;

            // Đăng ký sự kiện
            dgvBooks.CellContentClick += DgvBooks_CellContentClick;
            dgvBooks.CellClick += DgvBooks_CellClick;
        }

        private void DgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = sender as DataGridView;
            if (grid.Columns[e.ColumnIndex].Name == "BtnFine")
            {
                int bookId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Mã sách"].Value);
                string bookTitle = grid.Rows[e.RowIndex].Cells["Tên sách"].Value?.ToString() ?? "Không rõ";

                var loanDetail = _currentLoan.LoanDetails.FirstOrDefault(d => d.Book.BookId == bookId);
                if (loanDetail == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // using (var fineForm = new FineCreateForm(loanDetail))
                // {
                //     if (fineForm.ShowDialog() == DialogResult.OK && fineForm.CreatedFine != null)
                //     {
                //         // Đổi nút thành "Đã phạt"
                //         grid.Rows[e.RowIndex].Cells["BtnFine"].Value = "Đã phạt";
                //         ((DataGridViewButtonCell)grid.Rows[e.RowIndex].Cells["BtnFine"]).Style.BackColor = Color.FromArgb(220, 53, 69);
                //         ((DataGridViewButtonCell)grid.Rows[e.RowIndex].Cells["BtnFine"]).Style.ForeColor = Color.White;

                //         // Cập nhật tình trạng
                //         grid.Rows[e.RowIndex].Cells["Tình trạng"].Value = fineForm.CreatedFine.Reason;

                //         // Lưu tạm Fine vào LoanDetail (để sau này xử lý khi trả)
                //         if (loanDetail.Tag == null) loanDetail.Tag = new List<Fine>();
                //         ((List<Fine>)loanDetail.Tag).Add(fineForm.CreatedFine);
                //     }
                // }
            }
        }

        private void DgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) dgvBooks.ClearSelection();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            Confirmed = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Confirmed = false;
            this.Close();
        }
    }
}