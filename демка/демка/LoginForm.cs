using System;
using System.Windows.Forms;
using OOO_Obuv.Database;
using OOO_Obuv.Models;

namespace OOO_Obuv
{
    public partial class LoginForm : Form
    {
        public User CurrentUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Автоматически заполняем тестовые данные для удобства
            txtLogin.Text = "11111";
            txtPassword.Text = "11111";

            // Проверяем подключение при загрузке формы
            CheckDatabaseConnection();
        }

        private void CheckDatabaseConnection()
        {
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Проверьте настройки подключения к базе данных.\n\nИзмените логин и пароль в файле DatabaseHelper.cs",
                              "Настройка подключения",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Показываем курсор ожидания
            Cursor = Cursors.WaitCursor;
            btnLogin.Enabled = false;

            try
            {
                CurrentUser = DatabaseHelper.AuthenticateUser(login, password);

                if (CurrentUser != null)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            finally
            {
                // Восстанавливаем курсор и кнопку
                Cursor = Cursors.Default;
                btnLogin.Enabled = true;
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            CurrentUser = new User
            {
                RoleName = "Гость",
                FullName = "Гость"
            };
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Вход по нажатию Enter в поле пароля
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                btnLogin_Click(sender, e);
            }
        }
    }
}