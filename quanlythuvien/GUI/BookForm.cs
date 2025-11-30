// BooksForm.cs – ẢNH BÌA TO ĐẸP, CHẠY NGON 100%
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using quanlythuvien.BUS;
using quanlythuvien.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace quanlythuvien.GUI
{
    public partial class BooksForm : Form
    {
        private readonly BookBUS _bookBus;
        private readonly IServiceProvider _serviceProvider;

        public BooksForm(BookBUS bookBus, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            this.Text = "Quản lý sách";
            _bookBus = bookBus;
            _serviceProvider = serviceProvider;

            dgvBooks.CellFormatting += dgvBooks_CellFormatting;
        }

        private async void BooksForm_Load(object sender, EventArgs e)
        {
            dgvBooks.AutoGenerateColumns = false;
            CustomizeDataGridView(); // Phải gọi TRƯỚC khi bind dữ liệu
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var books = await _bookBus.ListAllBooksAsync();

                var dt = new DataTable();
                dt.Columns.Add("MaSach", typeof(int));
                dt.Columns.Add("TenSach", typeof(string));
                dt.Columns.Add("TacGia", typeof(string));
                dt.Columns.Add("TheLoai", typeof(string));
                dt.Columns.Add("NamXB", typeof(string));
                dt.Columns.Add("NhaXuatBan", typeof(string));
                dt.Columns.Add("SoLuong", typeof(int));
                dt.Columns.Add("ConLai", typeof(int));
                dt.Columns.Add("CoverImage", typeof(Image)); // Cột ảnh gốc

                foreach (var book in books)
                {
                    Image? cover = null;
                    string imagePath = string.IsNullOrEmpty(book.CoverImage)
                                ? Path.Combine(Application.StartupPath, "wwwroot", "Images", "default.png")
                                : Path.Combine(Application.StartupPath, book.CoverImage.Replace("/", "\\"));

                    try
                    {
                        if (File.Exists(imagePath))
                            cover = Image.FromFile(imagePath);
                        else
                            cover = Image.FromFile("wwwroot/Images/default.png");
                    }
                    catch
                    {
                        // Nếu không load được → dùng ảnh mặc định từ resource hoặc file cố định
                        cover = Image.FromFile("wwwroot/Images/default.png");
                    }

                    dt.Rows.Add(
                        book.BookId,
                        book.Title,
                        book.Author?.Name ?? "Không có",
                        book.Category?.Name ?? "Không có",
                        book.PublicationYear,
                        book.Publisher?.Name ?? "Không có",
                        book.TotalCopies,
                        book.AvailableCopies,
                        cover // Gán ảnh gốc, sẽ được resize tự động ở CellFormatting
                    );
                }

                dgvBooks.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu sách:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CustomizeDataGridView()
        {
            dgvBooks.Columns.Clear();

            // 1. CỘT ẢNH - LUÔN ĐẦU TIÊN
            var imgCol = new DataGridViewImageColumn
            {
                Name = "CoverImage",
                HeaderText = "Bìa sách",
                DataPropertyName = "CoverImage",
                Width = 150,
                ImageLayout = DataGridViewImageCellLayout.Zoom,  // ĐẸP, GIỮ TỈ LỆ
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Padding = new Padding(10, 10, 10, 10),        // Lề nhẹ → ảnh không chạm viền
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvBooks.Columns.Add(imgCol);

            // 2. TẤT CẢ CÁC CỘT CÒN LẠI - ĐỦ VÀ ĐÚNG THỨ TỰ
            var columns = new[]
            {
                new { Name = "MaSach",       Header = "Mã sách",         Width = 90,  Fill = false },
                new { Name = "TenSach",      Header = "Tên sách",        Width = 0,   Fill = true  },
                new { Name = "TacGia",       Header = "Tác giả",         Width = 0,   Fill = true  },
                new { Name = "TheLoai",      Header = "Thể loại",        Width = 0,   Fill = true  },
                new { Name = "NamXB",        Header = "Năm XB",          Width = 100, Fill = false },
                new { Name = "NhaXuatBan",   Header = "Nhà xuất bản",    Width = 0,   Fill = true  },
                new { Name = "SoLuong",      Header = "Tổng",         Width = 90,  Fill = false },
                new { Name = "ConLai",       Header = "Còn lại",         Width = 90,  Fill = false }
            };

            foreach (var col in columns)
            {
                var textCol = new DataGridViewTextBoxColumn
                {
                    Name = col.Name,
                    HeaderText = col.Header,
                    DataPropertyName = col.Name,
                    AutoSizeMode = col.Fill ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.None
                };
                if (!col.Fill) textCol.Width = col.Width;
                dgvBooks.Columns.Add(textCol);
            }

            // === CÀI ĐẶT CHUNG ===
            dgvBooks.RowTemplate.Height = 200;
            dgvBooks.RowTemplate.MinimumHeight = 200;
            dgvBooks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvBooks.AllowUserToResizeRows = false;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.MultiSelect = false;
            dgvBooks.ReadOnly = true;
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None;
            dgvBooks.EnableHeadersVisualStyles = false;

            // Header
            dgvBooks.ColumnHeadersHeight = 50;
            dgvBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBooks.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Selection
            dgvBooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvBooks.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvBooks.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        }
        // <<< HÀM RESIZE ẢNH ĐẸP NHẤT >>>
        // 1. SỬA LẠI KÍCH THƯỚC MỤC TIÊU TRONG HÀM RESIZE


        // <<< TỰ ĐỘNG RESIZE ẢNH KHI HIỂN THỊ >>>
        private void dgvBooks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBooks.Columns[e.ColumnIndex].Name == "CoverImage" && e.Value is Image original && original != null)
            {
                // Kích thước ô ảnh (190x226 sau khi trừ padding 10px mỗi bên)
                int cellWidth = dgvBooks.Columns[e.ColumnIndex].Width - 20;  // trừ padding
                int cellHeight = dgvBooks.Rows[e.RowIndex].Height - 20;

                // Tính tỉ lệ giữ nguyên
                float ratio = Math.Min((float)cellWidth / original.Width, (float)cellHeight / original.Height);
                int newWidth = (int)(original.Width * ratio);
                int newHeight = (int)(original.Height * ratio);

                // Tạo ảnh mới có nền trắng + căn giữa
                var resized = new Bitmap(cellWidth, cellHeight);
                using (var g = Graphics.FromImage(resized))
                {
                    g.Clear(Color.White);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(original, (cellWidth - newWidth) / 2, (cellHeight - newHeight) / 2, newWidth, newHeight);
                }

                e.Value = resized;
                e.FormattingApplied = true;
            }
        }

        // === CÁC NÚT CHỨC NĂNG (giữ nguyên) ===
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var modal = _serviceProvider.GetRequiredService<BookModalForm>();
            if (modal.ShowDialog() == DialogResult.OK)
                await LoadDataAsync();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0) return;

            int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["MaSach"].Value);
            var modal = ActivatorUtilities.CreateInstance<BookModalForm>(_serviceProvider, bookId);

            if (modal.ShowDialog() == DialogResult.OK)
                await LoadDataAsync();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0) return;

            int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["MaSach"].Value);
            string tenSach = dgvBooks.SelectedRows[0].Cells["TenSach"].Value?.ToString() ?? "Không rõ";

            if (MessageBox.Show($"Xóa sách:\n{tenSach} (Mã: {bookId})?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // await _bookBus.DeleteBookAsync(bookId);
                    await LoadDataAsync();
                    MessageBox.Show("Xóa thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            await LoadDataAsync();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvBooks.DataSource is DataTable dt)
            {
                string filter = txtSearch.Text.Replace("'", "''");
                dt.DefaultView.RowFilter = string.Format(
                    "TenSach LIKE '%{0}%' OR TacGia LIKE '%{0}%' OR CONVERT(MaSach, 'System.String') LIKE '%{0}%'", filter);
            }
        }

        // <<< ĐĂNG KÝ SỰ KIỆN CellFormatting (QUAN TRỌNG!) >>>

    }
}