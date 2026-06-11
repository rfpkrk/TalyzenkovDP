using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ChemicalWarehouseWPF1.Vives
{
    public partial class SuppliersView : Page
    {
        private readonly ChemicalWarehouseDBEntities3 _db;
        private readonly ObservableCollection<SupplierViewModel> _list;

        public SuppliersView()
        {
            InitializeComponent();
            _db = new ChemicalWarehouseDBEntities3();
            _list = new ObservableCollection<SupplierViewModel>();
            dgSuppliers.ItemsSource = _list;
            Loaded += (s, e) => LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            try
            {
                _list.Clear();
                var data = _db.Suppliers.Select(s => new SupplierViewModel
                {
                    SupplierID = s.SupplierID,
                    SupplierName = s.SupplierName ?? "",
                    ContactPerson = s.ContactPerson ?? "",
                    PhoneNumber = s.PhoneNumber ?? "",
                    Email = s.Email ?? "",
                    INN = s.INN ?? "",
                    KPP = s.KPP ?? "",
                    Address = s.Address ?? "",
                    IsActive = s.IsActive ?? true
                }).ToList();

                foreach (var s in data) _list.Add(s);

                txtCount.Text = _list.Count.ToString();
                txtStatus.Text = _list.Count > 0 ? $"Загружено: {_list.Count}" : "Нет данных";
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e) => ShowDialog(null);

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is SupplierViewModel sel)
                ShowDialog(_db.Suppliers.Find(sel.SupplierID));
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is SupplierViewModel selected)
            {
                var result = MessageBox.Show($"Удалить поставщика \"{selected.SupplierName}\"?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var supplier = _db.Suppliers.Find(selected.SupplierID);
                        if (supplier != null)
                        {
                            _db.Suppliers.Remove(supplier);
                            _db.SaveChanges();
                            LoadSuppliers();
                            txtStatus.Text = $"Поставщик \"{selected.SupplierName}\" удален!";

                            btnEdit.IsEnabled = false;
                            btnDelete.IsEnabled = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        txtStatus.Text = $"Ошибка удаления: {ex.Message}";
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ShowDialog(Suppliers supplier)
        {
            var dlg = new SupplierDialog(_db, supplier) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
            {
                LoadSuppliers();
                txtStatus.Text = supplier == null ? "Поставщик добавлен" : "Поставщик обновлен";
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSuppliers();
            if (txtSearch != null) txtSearch.Text = "";
            txtStatus.Text = "Список обновлен";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            if (_list.Count == 0) return;
            string text = txtSearch.Text?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(text))
            {
                dgSuppliers.ItemsSource = _list;
                txtStatus.Text = $"Показано {_list.Count} из {_list.Count}";
            }
            else
            {
                var filtered = _list.Where(s =>
                    s.SupplierName.ToLower().Contains(text) ||
                    s.ContactPerson.ToLower().Contains(text) ||
                    s.PhoneNumber.ToLower().Contains(text) ||
                    s.Email.ToLower().Contains(text) ||
                    s.INN.ToLower().Contains(text)).ToList();

                dgSuppliers.ItemsSource = filtered;
                txtStatus.Text = $"Найдено {filtered.Count} из {_list.Count}";
            }
        }

        private void DgSuppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnEdit.IsEnabled = dgSuppliers.SelectedItem != null;
            btnDelete.IsEnabled = dgSuppliers.SelectedItem != null;
        }
    }

    public class SupplierViewModel
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ContactPerson { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string INN { get; set; }
        public string KPP { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
    }
}