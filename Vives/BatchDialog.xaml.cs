using System;
using System.Linq;
using System.Windows;

namespace ChemicalWarehouseWPF1.Vives
{
    public partial class BatchDialog : Window
    {
        private readonly ChemicalWarehouseDBEntities3 _db;
        private readonly ReagentBatches _batch;
        private readonly bool _isEdit;

        public BatchDialog(ChemicalWarehouseDBEntities3 db, ReagentBatches batch = null)
        {
            InitializeComponent();
            _db = db;
            _isEdit = batch != null;
            _batch = batch ?? new ReagentBatches();

            LoadComboBoxes();
            if (_isEdit) LoadData();
            Title = _isEdit ? "Редактирование партии" : "Новая партия";
        }

        private void LoadComboBoxes()
        {
            try
            {
                cmbReagent.ItemsSource = _db.Reagents.Where(r => r.IsActive == true).ToList();
                cmbSupplier.ItemsSource = _db.Suppliers.Where(s => s.IsActive == true).ToList();
                cmbLocation.ItemsSource = _db.StorageLocations.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}");
            }
        }

        private void LoadData()
        {
            txtBatchNumber.Text = _batch.BatchNumber;
            cmbReagent.SelectedValue = _batch.ReagentID;
            cmbSupplier.SelectedValue = _batch.SupplierID;
            dpArrivalDate.SelectedDate = _batch.ArrivalDate;
            dpExpirationDate.SelectedDate = _batch.ExpirationDate;
            txtQuantity.Text = _batch.CurrentQuantity.ToString();
            cmbLocation.SelectedValue = _batch.LocationID;
            txtNotes.Text = _batch.Notes;
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtBatchNumber.Text))
            {
                MessageBox.Show("Введите номер партии", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (cmbReagent.SelectedValue == null)
            {
                MessageBox.Show("Выберите реагент", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (cmbSupplier.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (dpArrivalDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату прихода", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (dpExpirationDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите срок годности", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtQuantity.Text) || !decimal.TryParse(txtQuantity.Text, out decimal q) || q <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (cmbLocation.SelectedValue == null)
            {
                MessageBox.Show("Выберите место хранения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void Save()
        {
            try
            {
                _batch.BatchNumber = txtBatchNumber.Text.Trim();
                _batch.ReagentID = (int)cmbReagent.SelectedValue;
                _batch.SupplierID = (int)cmbSupplier.SelectedValue;
                _batch.ArrivalDate = dpArrivalDate.SelectedDate.Value;
                _batch.ExpirationDate = dpExpirationDate.SelectedDate.Value;
                _batch.CurrentQuantity = decimal.Parse(txtQuantity.Text);
                _batch.InitialQuantity = _isEdit ? _batch.InitialQuantity : _batch.CurrentQuantity;
                _batch.LocationID = (int)cmbLocation.SelectedValue;
                _batch.Notes = txtNotes.Text?.Trim();
                _batch.IsAvailable = true;

                if (!_isEdit)
                    _db.ReagentBatches.Add(_batch);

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
            var result = MessageBox.Show("Вы уверены, что хотите отменить?\nВсе несохраненные данные будут потеряны.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }
    }
}