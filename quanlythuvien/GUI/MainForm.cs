// MainForm.cs – ĐÃ SỬA HOÀN HẢO CHO DI
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace quanlythuvien.GUI
{
    public partial class MainForm : Form
    {
        private Button? currentButton;
        private Form? activeForm;
        private readonly IServiceProvider _serviceProvider;

        // DI inject IServiceProvider để lấy các Form khác
        public MainForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender is not Button button) return;

            if (currentButton != button)
            {
                DisableButton();
                currentButton = button;
                currentButton.BackColor = Color.FromArgb(0, 102, 204);
                currentButton.ForeColor = Color.White;
                currentButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            }
        }

        private void DisableButton()
        {
            foreach (Control ctrl in panelMenu.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(52, 73, 94);
                    btn.ForeColor = Color.FromArgb(230, 234, 241);
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                }
            }
        }

        private void OpenChildForm<T>(object btnSender) where T : Form
        {
            activeForm?.Close();
            ActivateButton(btnSender);

            // Dùng DI để lấy form thay vì new
            activeForm = _serviceProvider.GetRequiredService<T>();
            activeForm.TopLevel = false;
            activeForm.FormBorderStyle = FormBorderStyle.None;
            activeForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(activeForm);
            panelDesktop.Tag = activeForm;
            activeForm.BringToFront();
            activeForm.Show();
            lblTitle.Text = activeForm.Text;
        }

        // Các nút menu – giờ chỉ cần gọi OpenChildForm<BooksForm>(sender)
        private void btnBooks_Click(object sender, EventArgs e) => OpenChildForm<BooksForm>(sender);
        private void btnMembers_Click(object sender, EventArgs e) => OpenChildForm<MembersForm>(sender);
        private void btnBorrowReturn_Click(object sender, EventArgs e) => OpenChildForm<BorrowReturnForm>(sender);
        private void btnStaff_Click(object sender, EventArgs e) => OpenChildForm<StaffForm>(sender);
        private void btnPublisher_Click(object sender, EventArgs e) => OpenChildForm<PublisherForm>(sender);
        private void btnAuthor_Click(object sender, EventArgs e) => OpenChildForm<AuthorForm>(sender);
        private void btnFine_Click(object sender, EventArgs e) => OpenChildForm<FineForm>(sender);
        private void btnBorrowBook_Click(object sender, EventArgs e) => OpenChildForm<BorrowBookForm>(sender);

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                // Có thể mở LoginForm ở đây nếu cần
            }
        }

        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();
    }
}