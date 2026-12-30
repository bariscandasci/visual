using KampusEkipmanTakip.Data;
using KampusEkipmanTakip.Models;

namespace KampusEkipmanTakip.Forms
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object? sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0; // Staff
            LoadCategories();
            LoadUsers();
        }

        private void LoadCategories()
        {
            var cats = DatabaseHelper.GetAllCategories();
            dgvCategories.DataSource = cats.Select(c => new { c.Id, Kategori = c.CategoryName }).ToList();
        }

        private void LoadUsers()
        {
            var users = DatabaseHelper.GetAllUsers();
            dgvUsers.DataSource = users.Select(u => new
            {
                u.Id,
                KullaniciAdi = u.Username,
                AdSoyad = u.FullName,
                Rol = u.Role
            }).ToList();
        }

        private void btnAddCat_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Kategori adı boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.AddCategory(txtCategoryName.Text.Trim());
                txtCategoryName.Clear();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kategori eklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCat_Click(object? sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvCategories.SelectedRows[0].Cells["Id"].Value);

            try
            {
                DatabaseHelper.DeleteCategory(id);
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bu kategoriye bağlı ekipman olduğu için silinemez.\nDetay: {ex.Message}",
                    "İlişkisel Kısıtlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Tüm kullanıcı alanlarını doldurun.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.AddUser(new User
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role = cmbRole.Text
                });
                txtUsername.Clear();
                txtPassword.Clear();
                txtFullName.Clear();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcı eklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["Id"].Value);

            if (DatabaseHelper.CurrentUser?.Id == id)
            {
                MessageBox.Show("Oturumu açık olan kendi kullanıcınızı silemezsiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.DeleteUser(id);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcı silinemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
