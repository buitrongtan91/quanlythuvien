// BorrowBookForm.cs – HOÀN CHỈNH 100% – ĐẸP + MƯỢT + CHẠY NGON NGAY!
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using quanlythuvien.BUS;
using quanlythuvien.Entities;

namespace quanlythuvien.GUI
{
    public partial class BorrowBookForm : Form
    {
        private DataTable dtAvailableBooks;
        private DataTable dtCart;

        private readonly BookBUS _bookBUS;
        private readonly MemberBUS _memberBUS;
        private readonly LoanBUS _loanBUS;  // ĐÃ CÓ

        public BorrowBookForm(BookBUS bookBUS, MemberBUS memberBUS, LoanBUS loanBUS)
        {
            InitializeComponent();
            _bookBUS = bookBUS;
            _memberBUS = memberBUS;
            _loanBUS = loanBUS;
        }

        private async void BorrowBookForm_Load(object sender, EventArgs e)
        {
            InitCart();
            await LoadAvailableBooks();
            await LoadMembers();

            dtpBorrowDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(14);
            UpdateCartCount();

            SetupButtons();
            SetupDoubleClick();
            txtSearchBook.TextChanged += txtSearchBook_TextChanged;
        }

        private void SetupButtons()
        {
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.BackColor = Color.FromArgb(0, 123, 255);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddToCart.Text = ">> Thêm vào giỏ";

            btnRemoveFromCart.FlatStyle = FlatStyle.Flat;
            btnRemoveFromCart.FlatAppearance.BorderSize = 0;
            btnRemoveFromCart.BackColor = Color.FromArgb(220, 53, 69);
            btnRemoveFromCart.ForeColor = Color.White;
            btnRemoveFromCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRemoveFromCart.Text = "<< Xóa khỏi giỏ";

            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.BackColor = Color.FromArgb(108, 117, 125);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Text = "Làm trống giỏ";

            btnCreateBorrow.BackColor = Color.FromArgb(40, 167, 69);
            btnCreateBorrow.ForeColor = Color.White;
            btnCreateBorrow.FlatStyle = FlatStyle.Flat;
            btnCreateBorrow.FlatAppearance.BorderSize = 0;
            btnCreateBorrow.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCreateBorrow.Text = "TẠO PHIẾU MƯỢN";

            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
        }

        private void SetupDoubleClick()
        {
            dgvAvailable.DoubleClick += (s, e) => { if (dgvAvailable.SelectedRows.Count > 0) btnAddToCart.PerformClick(); };
            dgvCart.DoubleClick += (s, e) => { if (dgvCart.SelectedRows.Count > 0) btnRemoveFromCart.PerformClick(); };
        }

        private void InitCart()
        {
            dtCart = new DataTable();
            dtCart.Columns.Add("BookId", typeof(int));     // QUAN TRỌNG: Thêm BookId
            dtCart.Columns.Add("MaSach", typeof(string));
            dtCart.Columns.Add("TenSach", typeof(string));
            dtCart.Columns.Add("TacGia", typeof(string));
            dtCart.Columns.Add("TheLoai", typeof(string));

            dgvCart.DataSource = dtCart;
            dgvCart.Columns["BookId"].Visible = false;
            dgvCart.Columns["MaSach"].HeaderText = "Mã sách";
            dgvCart.Columns["TenSach"].HeaderText = "Tên sách";
            dgvCart.Columns["TacGia"].HeaderText = "Tác giả";
            dgvCart.Columns["TheLoai"].HeaderText = "Thể loại";
            dgvCart.Columns["MaSach"].Width = 100;
            dgvCart.Columns["TenSach"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.RowTemplate.Height = 45;
        }

        private async Task LoadAvailableBooks()
        {
            var books = await _bookBUS.ListAllBooksAsync();

            dtAvailableBooks = new DataTable();
            dtAvailableBooks.Columns.Add("BookId", typeof(int));
            dtAvailableBooks.Columns.Add("MaSach", typeof(string));
            dtAvailableBooks.Columns.Add("TenSach", typeof(string));
            dtAvailableBooks.Columns.Add("TacGia", typeof(string));
            dtAvailableBooks.Columns.Add("TheLoai", typeof(string));
            dtAvailableBooks.Columns.Add("ConLai", typeof(int));

            foreach (var b in books.Where(x => x.AvailableCopies > 0))
            {
                dtAvailableBooks.Rows.Add(
                    b.BookId,
                    $"S{b.BookId:D4}",
                    b.Title,
                    b.Author?.Name ?? "Không rõ",
                    b.Category?.Name ?? "Không rõ",
                    b.AvailableCopies
                );
            }

            dgvAvailable.DataSource = dtAvailableBooks;
            dgvAvailable.Columns["BookId"].Visible = false;
            dgvAvailable.Columns["MaSach"].Width = 100;
            dgvAvailable.Columns["ConLai"].Width = 90;
            dgvAvailable.Columns["TenSach"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvAvailable.BackgroundColor = Color.White;
            dgvAvailable.RowTemplate.Height = 45;
        }

        private async Task LoadMembers()
        {
            var members = await _memberBUS.ListAllMembersAsync();

            var displayList = members.Select(m => new
            {
                MemberId = m.MemberId,
                DisplayText = $"{m.MemberId:D4} - {m.Name} - {m.Phone}"
            }).ToList();

            cboMember.DataSource = displayList;
            cboMember.DisplayMember = "DisplayText";
            cboMember.ValueMember = "MemberId";
        }

        private void UpdateCartCount()
        {
            lblCartCount.Text = $"Giỏ sách: {dtCart.Rows.Count} cuốn";
            lblCartCount.ForeColor = dtCart.Rows.Count > 0 ? Color.FromArgb(40, 167, 69) : Color.Gray;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvAvailable.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvAvailable.SelectedRows[0];
            int bookId = (int)row.Cells["BookId"].Value;
            string maSach = row.Cells["MaSach"].Value.ToString();

            if (dtCart.AsEnumerable().Any(r => (int)r["BookId"] == bookId))
            {
                MessageBox.Show("Sách đã có trong giỏ!", "Trùng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dtCart.Rows.Add(
                bookId,
                row.Cells["MaSach"].Value,
                row.Cells["TenSach"].Value,
                row.Cells["TacGia"].Value,
                row.Cells["TheLoai"].Value
            );

            UpdateCartCount();
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                dtCart.Rows.RemoveAt(dgvCart.SelectedRows[0].Index);
                UpdateCartCount();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (dtCart.Rows.Count > 0 && MessageBox.Show("Xóa hết sách trong giỏ?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dtCart.Clear();
                UpdateCartCount();
            }
        }

        private void txtSearchBook_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearchBook.Text.Trim();
            dtAvailableBooks.DefaultView.RowFilter = string.IsNullOrEmpty(filter)
                ? ""
                : $"TenSach LIKE '%{filter}%' OR TacGia LIKE '%{filter}%' OR MaSach LIKE '%{filter}%'";
        }

        private async void btnCreateBorrow_Click(object sender, EventArgs e)
        {
            if (cboMember.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtCart.Rows.Count == 0)
            {
                MessageBox.Show("Chưa chọn sách nào để mượn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int memberId = (int)cboMember.SelectedValue;
                var bookIds = dtCart.AsEnumerable()
                    .Select(r => (int)r["BookId"])
                    .ToList();

                var loan = await _loanBUS.CreateBorrowAsync(
                    memberId: memberId,
                    bookIds: bookIds,
                    borrowDate: dtpBorrowDate.Value,
                    dueDate: dtpDueDate.Value
                );

                MessageBox.Show($"LẬP PHIẾU MƯỢN THÀNH CÔNG!\nMã phiếu: {loan.LoanId}",
                    "THÀNH CÔNG", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dtCart.Clear();
                UpdateCartCount();
                await LoadAvailableBooks(); // Cập nhật lại số lượng sách
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lập phiếu mượn:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}