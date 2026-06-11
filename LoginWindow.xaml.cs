using ChemicalWarehouseWPF1.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ChemicalWarehouseWPF1
{
    public partial class LoginWindow : Window
    {
        public UserModel CurrentUser { get; private set; }
        private string _captchaCode;
        private readonly Random _random = new Random();

        public LoginWindow()
        {
            InitializeComponent();

            // Запрещаем перемещение окна
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            // Принудительное центрирование
            this.Loaded += (s, e) =>
            {
                CenterWindowOnScreen();
                txtUsername.Focus();
            };

            GenerateCaptcha();
        }

        // Принудительное центрирование окна
        private void CenterWindowOnScreen()
        {
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;
            double windowWidth = this.Width;
            double windowHeight = this.Height;

            this.Left = (screenWidth - windowWidth) / 2;
            this.Top = (screenHeight - windowHeight) / 2;
        }

        private void GenerateCaptcha()
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ123456789";
            int length = _random.Next(5, 7);
            _captchaCode = "";
            for (int i = 0; i < length; i++)
            {
                _captchaCode += chars[_random.Next(chars.Length)];
            }
            string displayCode = string.Join(" ", _captchaCode.ToCharArray());
            txtCaptcha.Text = displayCode;
            txtCaptchaInput.Text = "";
        }

        private void BtnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
            txtCaptchaInput.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;
            string captchaInput = txtCaptchaInput.Text.Trim().ToUpper();

            // Проверка заполнения полей
            if (string.IsNullOrEmpty(username))
            {
                ShowMessage("Ошибка ввода", "Введите логин", MessageBoxImage.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowMessage("Ошибка ввода", "Введите пароль", MessageBoxImage.Warning);
                txtPassword.Focus();
                return;
            }

            // Проверка капчи
            if (string.IsNullOrEmpty(captchaInput))
            {
                ShowMessage("Ошибка ввода", "Введите код подтверждения", MessageBoxImage.Warning);
                txtCaptchaInput.Focus();
                return;
            }

            if (captchaInput != _captchaCode)
            {
                ShowMessage("Ошибка подтверждения", "Неверный код подтверждения", MessageBoxImage.Warning);
                GenerateCaptcha();
                txtCaptchaInput.Focus();
                return;
            }

            try
            {
                using (var context = new ChemicalWarehouseDBEntities3())
                {
                    var user = context.Users
                        .FirstOrDefault(u => u.Username == username
                                          && u.Password == password
                                          && u.IsActive == true);
                    if (user != null)
                    {
                        string roleName = "Пользователь";
                        if (user.RoleID > 0)
                        {
                            var role = context.UserRoles.Find(user.RoleID);
                            roleName = role?.RoleName ?? "Пользователь";
                        }

                        CurrentUser = new UserModel
                        {
                            UserID = user.UserID,
                            Username = user.Username,
                            Login = user.Username,
                            FirstName = user.FirstName ?? "",
                            LastName = user.LastName ?? "",
                            MiddleName = user.MiddleName ?? "",
                            RoleName = roleName,
                            IsActive = true
                        };

                        user.LastLoginDate = DateTime.Now;
                        context.SaveChanges();

                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        ShowMessage("Ошибка авторизации", "Неверный логин или пароль", MessageBoxImage.Error);
                        txtPassword.Password = "";
                        GenerateCaptcha();
                        txtUsername.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Ошибка подключения",
                    $"Не удалось подключиться к базе данных:\n{ex.Message}\n\n" +
                    "Проверьте:\n" +
                    "1. Подключен ли компьютер к сети\n" +
                    "2. Запущен ли SQL Server\n" +
                    "3. Правильно ли указан источник данных в строке подключения",
                    MessageBoxImage.Error);
            }
        }

        private void ShowMessage(string title, string message, MessageBoxImage icon)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void UpdateLoginButton()
        {
            btnLogin.IsEnabled = !string.IsNullOrEmpty(txtUsername.Text) &&
                                !string.IsNullOrEmpty(txtPassword.Password) &&
                                !string.IsNullOrEmpty(txtCaptchaInput.Text);
        }

        private void TxtUsername_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateLoginButton();
        }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdateLoginButton();
        }

        private void TxtCaptchaInput_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateLoginButton();
        }
    }
}