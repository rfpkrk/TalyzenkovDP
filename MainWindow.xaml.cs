using ChemicalWarehouseWPF1.Models;
using ChemicalWarehouseWPF1.Views;
using ChemicalWarehouseWPF1.Vives;
using System;
using System.Windows;
using System.Windows.Threading;

namespace ChemicalWarehouseWPF1
{
    public partial class MainWindow : Window
    {
        private UserModel _currentUser;
        private DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            ShowLoginWindow();
            StartClock();
        }

        private void ShowLoginWindow()
        {
            var loginWindow = new LoginWindow
            {
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (loginWindow.ShowDialog() == true)
            {
                _currentUser = loginWindow.CurrentUser;
                UpdateUserInfo();
                NavigateToReagents();
            }
            else
            {
                Application.Current.Shutdown();
            }
        }

        private void UpdateUserInfo()
        {
            if (_currentUser != null)
            {
                txtUserName.Text = _currentUser.FullName ?? _currentUser.Username;
                txtUserRole.Text = _currentUser.RoleName ?? "Пользователь";

                string initials = "";
                if (!string.IsNullOrEmpty(_currentUser.FirstName))
                    initials += _currentUser.FirstName[0];
                if (!string.IsNullOrEmpty(_currentUser.LastName))
                    initials += _currentUser.LastName[0];

                txtUserInitials.Text = string.IsNullOrEmpty(initials) ? "U" : initials;
                txtStatus.Text = $"Добро пожаловать, {_currentUser.ShortName ?? _currentUser.Username}!";
            }
        }

        private void StartClock()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += (s, e) =>
            {
                txtDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            };
            _timer.Start();
        }

        private void NavigateToReagents()
        {
            MainFrame.Navigate(new ReagentsView());
        }

        // === НАВИГАЦИЯ ПО МЕНЮ ===
        private void MenuReagents_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new ReagentsView());

        private void MenuBatches_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new BatchesView());

        private void MenuStock_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new StockView());

        private void MenuExpiring_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new ExpiringView());

        private void MenuSuppliers_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new SuppliersView());

        // Новая кнопка "Учёт"
        private void MenuAccounts_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new AccountsView());

        
        

        protected override void OnClosed(EventArgs e)
        {
            _timer?.Stop();
            base.OnClosed(e);
        }
    }
}