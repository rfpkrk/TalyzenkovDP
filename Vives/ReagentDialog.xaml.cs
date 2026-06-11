using ChemicalWarehouseWPF1.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ChemicalWarehouseWPF1.Vives
{
    public partial class ReagentDialog : Window
    {
        private readonly ChemicalWarehouseDBEntities3 _db;
        private readonly Reagents _reagent;
        private readonly bool _isEdit;

        public ReagentDialog(ChemicalWarehouseDBEntities3 db, Reagents reagent = null)
        {
            InitializeComponent();
            _db = db;
            _isEdit = reagent != null;
            _reagent = reagent ?? new Reagents();

            LoadComboBoxes();
            if (_isEdit) LoadData();
            Title = _isEdit ? "✏️ Редактирование реагента" : "➕ Новый реагент";

            this.Loaded += (s, e) => txtReagentCode.Focus();
        }

        private void LoadComboBoxes()
        {
            try
            {
                var types = _db.ReagentTypes?.ToList();
                var hazardClasses = _db.HazardClasses?.ToList();
                var units = _db.UnitsOfMeasure?.ToList();

                cmbType.ItemsSource = types;
                cmbHazardClass.ItemsSource = hazardClasses;
                cmbUnit.ItemsSource = units;

                // Установка значений по умолчанию
                if (types != null && types.Count > 0)
                    cmbType.SelectedIndex = 0;
                if (units != null && units.Count > 0)
                    cmbUnit.SelectedIndex = 0;
                if (hazardClasses != null && hazardClasses.Count > 0)
                    cmbHazardClass.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            txtReagentCode.Text = _reagent.ReagentCode ?? "";
            txtReagentName.Text = _reagent.ReagentName ?? "";
            txtChemicalFormula.Text = _reagent.ChemicalFormula ?? "";
            txtCASNumber.Text = _reagent.CASNumber ?? "";

            // Установка выбранных значений
            if (_reagent.TypeID > 0)
            {
                var type = cmbType.ItemsSource?.Cast<ReagentTypes>().FirstOrDefault(t => t.TypeID == _reagent.TypeID);
                if (type != null) cmbType.SelectedItem = type;
            }

            // Исправлено: используем HazardClassID для поиска
            if (_reagent.HazardClassID > 0)
            {
                var hazard = cmbHazardClass.ItemsSource?.Cast<HazardClasses>().FirstOrDefault(h => h.HazardClassID == _reagent.HazardClassID);
                if (hazard != null) cmbHazardClass.SelectedItem = hazard;
            }

            if (_reagent.UnitID > 0)
            {
                var unit = cmbUnit.ItemsSource?.Cast<UnitsOfMeasure>().FirstOrDefault(u => u.UnitID == _reagent.UnitID);
                if (unit != null) cmbUnit.SelectedItem = unit;
            }

            txtMinStock.Text = _reagent.MinStockLevel?.ToString() ?? "";
            txtMaxStock.Text = _reagent.MaxStockLevel?.ToString() ?? "";
            chkIsActive.IsChecked = _reagent.IsActive;
        }

        private bool Validate()
        {
            // Код реагента
            if (string.IsNullOrWhiteSpace(txtReagentCode.Text))
            {
                ShowError("Введите код реагента", txtReagentCode);
                return false;
            }

            // Наименование реагента
            if (string.IsNullOrWhiteSpace(txtReagentName.Text))
            {
                ShowError("Введите наименование реагента", txtReagentName);
                return false;
            }

            // Тип реагента
            if (cmbType.SelectedItem == null)
            {
                ShowError("Выберите тип реагента", cmbType);
                return false;
            }

            // Единица измерения
            if (cmbUnit.SelectedItem == null)
            {
                ShowError("Выберите единицу измерения", cmbUnit);
                return false;
            }

            // Минимальный запас
            if (!string.IsNullOrWhiteSpace(txtMinStock.Text))
            {
                if (!decimal.TryParse(txtMinStock.Text, out decimal minStock))
                {
                    ShowError("Минимальный запас должен быть числовым значением!\nПример: 10,5 или 100", txtMinStock);
                    return false;
                }
                if (minStock < 0)
                {
                    ShowError("Минимальный запас не может быть отрицательным!", txtMinStock);
                    return false;
                }
            }

            // Максимальный запас
            if (!string.IsNullOrWhiteSpace(txtMaxStock.Text))
            {
                if (!decimal.TryParse(txtMaxStock.Text, out decimal maxStock))
                {
                    ShowError("Максимальный запас должен быть числовым значением!\nПример: 10,5 или 100", txtMaxStock);
                    return false;
                }
                if (maxStock < 0)
                {
                    ShowError("Максимальный запас не может быть отрицательным!", txtMaxStock);
                    return false;
                }
            }

            // Проверка что минимальный запас не больше максимального
            if (!string.IsNullOrWhiteSpace(txtMinStock.Text) && !string.IsNullOrWhiteSpace(txtMaxStock.Text))
            {
                decimal minStock = decimal.Parse(txtMinStock.Text);
                decimal maxStock = decimal.Parse(txtMaxStock.Text);

                if (minStock > maxStock)
                {
                    ShowError("Минимальный запас не может быть больше максимального!", txtMinStock);
                    return false;
                }
            }

            return true;
        }

        private void ShowError(string message, UIElement control)
        {
            MessageBox.Show(message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            control.Focus();

            // Подсветка поля красным
            if (control is TextBox textBox)
            {
                textBox.Background = Brushes.LightPink;
                System.Windows.Threading.Dispatcher.CurrentDispatcher.InvokeAsync(() =>
                {
                    System.Threading.Thread.Sleep(500);
                    textBox.Background = Brushes.White;
                }, System.Windows.Threading.DispatcherPriority.Background);
            }
        }

        private void Save()
        {
            try
            {
                _reagent.ReagentCode = txtReagentCode.Text.Trim();
                _reagent.ReagentName = txtReagentName.Text.Trim();
                _reagent.ChemicalFormula = string.IsNullOrWhiteSpace(txtChemicalFormula.Text) ? null : txtChemicalFormula.Text.Trim();
                _reagent.CASNumber = string.IsNullOrWhiteSpace(txtCASNumber.Text) ? null : txtCASNumber.Text.Trim();

                // Получение выбранных значений
                if (cmbType.SelectedItem is ReagentTypes selectedType)
                    _reagent.TypeID = selectedType.TypeID;

                // Исправлено: используем HazardClassID
                if (cmbHazardClass.SelectedItem is HazardClasses selectedHazard)
                    _reagent.HazardClassID = selectedHazard.HazardClassID;
                else
                    _reagent.HazardClassID = null;

                if (cmbUnit.SelectedItem is UnitsOfMeasure selectedUnit)
                    _reagent.UnitID = selectedUnit.UnitID;

                // Минимальный запас
                if (!string.IsNullOrWhiteSpace(txtMinStock.Text) && decimal.TryParse(txtMinStock.Text, out decimal minStock))
                    _reagent.MinStockLevel = minStock;
                else
                    _reagent.MinStockLevel = null;

                // Максимальный запас
                if (!string.IsNullOrWhiteSpace(txtMaxStock.Text) && decimal.TryParse(txtMaxStock.Text, out decimal maxStock))
                    _reagent.MaxStockLevel = maxStock;
                else
                    _reagent.MaxStockLevel = null;

                _reagent.IsActive = chkIsActive.IsChecked ?? true;

                if (!_isEdit)
                {
                    _reagent.CreatedDate = DateTime.Now;
                    _db.Reagents.Add(_reagent);
                }

                _db.SaveChanges();

                MessageBox.Show($"✅ Реагент успешно {(_isEdit ? "обновлен" : "добавлен")}!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка сохранения: {ex.Message}\n\n{ex.InnerException?.Message}", "Ошибка",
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