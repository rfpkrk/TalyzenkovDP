using System;
using System.Windows;
using ChemicalWarehouseWPF1.Models;

namespace ChemicalWarehouseWPF1.Vives
{
    public partial class SupplierDialog : Window
    {
        private readonly ChemicalWarehouseDBEntities3 _db;
        private readonly Suppliers _supplier;
        private readonly bool _isEdit;

        public SupplierDialog(ChemicalWarehouseDBEntities3 db, Suppliers supplier = null)
        {
            InitializeComponent();
            _db = db;
            _isEdit = supplier != null;
            _supplier = supplier ?? new Suppliers();

            if (_isEdit) LoadData();
            Title = _isEdit ? "Редактирование поставщика" : "Новый поставщик";

            // Устанавливаем фокус
            this.Loaded += (s, e) => txtSupplierName.Focus();
        }

        private void LoadData()
        {
            txtSupplierName.Text = _supplier.SupplierName ?? "";
            txtContactPerson.Text = _supplier.ContactPerson ?? "";
            txtPhone.Text = _supplier.PhoneNumber ?? "";
            txtEmail.Text = _supplier.Email ?? "";
            txtINN.Text = _supplier.INN ?? "";
            txtKPP.Text = _supplier.KPP ?? "";
            txtAddress.Text = _supplier.Address ?? "";
            chkIsActive.IsChecked = _supplier.IsActive;
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("Введите наименование поставщика", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSupplierName.Focus();
                return false;
            }
            return true;
        }

        private void Save()
        {
            try
            {
                _supplier.SupplierName = txtSupplierName.Text.Trim();
                _supplier.ContactPerson = txtContactPerson.Text?.Trim();
                _supplier.PhoneNumber = txtPhone.Text?.Trim();
                _supplier.Email = txtEmail.Text?.Trim();
                _supplier.INN = txtINN.Text?.Trim();
                _supplier.KPP = txtKPP.Text?.Trim();
                _supplier.Address = txtAddress.Text?.Trim();
                _supplier.IsActive = chkIsActive.IsChecked ?? true;

                if (!_isEdit)
                {
                    _db.Suppliers.Add(_supplier);
                }

                _db.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (Validate()) Save();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                BtnCancel_Click(sender, e);
            }
            else if (e.Key == System.Windows.Input.Key.Enter)
            {
                if (Validate()) Save();
            }
        }

        private void TextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                if (Validate()) Save();
            }
        }
    }
}