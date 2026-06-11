using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ChemicalWarehouseWPF1.Views
{
    public partial class AccountsView : Page
    {
        public AccountsView()
        {
            InitializeComponent();

            // Используем Dispatcher для безопасной установки дат
            this.Loaded += (s, e) =>
            {
                // Проверяем существование элементов перед использованием
                if (dpStartDate != null)
                    dpStartDate.SelectedDate = DateTime.Now.AddMonths(-1);
                if (dpEndDate != null)
                    dpEndDate.SelectedDate = DateTime.Now;

                LoadOperations();
            };
        }

        private void LoadOperations()
        {
            try
            {
                // Демо-данные (без базы данных)
                var demoData = GetDemoData();

                // Применяем фильтры
                var filteredData = demoData.AsEnumerable();

                // Фильтр по типу
                if (cmbFilterType != null && cmbFilterType.SelectedItem is ComboBoxItem selectedItem && selectedItem.Content.ToString() != "Все")
                {
                    string filterType = selectedItem.Content.ToString();
                    filteredData = filteredData.Where(o => o.OperationType == filterType);
                }

                // Фильтр по датам с проверкой на null
                if (dpStartDate != null && dpStartDate.SelectedDate.HasValue)
                {
                    var startDate = dpStartDate.SelectedDate.Value.Date;
                    filteredData = filteredData.Where(o => o.OperationDate >= startDate);
                }
                if (dpEndDate != null && dpEndDate.SelectedDate.HasValue)
                {
                    var endDate = dpEndDate.SelectedDate.Value.Date.AddDays(1);
                    filteredData = filteredData.Where(o => o.OperationDate <= endDate);
                }

                var data = filteredData.OrderByDescending(o => o.OperationDate).ToList();

                if (data.Count == 0)
                {
                    MessageBox.Show("Нет данных за выбранный период", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Проверяем существование DataGrid
                if (dgOperations != null)
                {
                    dgOperations.ItemsSource = data;
                }

                // Подсчет статистики с проверкой на null
                decimal totalIncome = data
                    .Where(o => o.OperationType == "Приход")
                    .Sum(o => o.Quantity);

                decimal totalOutcome = data
                    .Where(o => o.OperationType == "Расход")
                    .Sum(o => o.Quantity);

                if (txtTotalOperations != null)
                    txtTotalOperations.Text = data.Count.ToString();
                if (txtIncome != null)
                    txtIncome.Text = totalIncome.ToString("F0");
                if (txtOutcome != null)
                    txtOutcome.Text = totalOutcome.ToString("F0");
                if (txtTurnover != null)
                    txtTurnover.Text = (totalIncome + totalOutcome).ToString("F0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<OperationItem> GetDemoData()
        {
            return new List<OperationItem>
            {
                // Приходы
                new OperationItem { OperationDate = new DateTime(2026, 5, 7, 10, 30, 0), OperationType = "Приход", ReagentName = "Соляная кислота", Quantity = 50, UnitSymbol = "л", BatchNumber = "П-001", DocumentNumber = "НП-001", SupplierName = "ООО ХимТорг", Notes = "Новая партия", Purpose = "Для склада" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 10, 14, 15, 0), OperationType = "Приход", ReagentName = "Натрий хлористый", Quantity = 100, UnitSymbol = "кг", BatchNumber = "П-002", DocumentNumber = "НП-002", SupplierName = "ООО Реактив", Notes = "Поступление", Purpose = "Для склада" },
                new OperationItem { OperationDate = new DateTime(2026, 4, 27, 9, 45, 0), OperationType = "Приход", ReagentName = "Серная кислота", Quantity = 30, UnitSymbol = "л", BatchNumber = "П-003", DocumentNumber = "НП-003", SupplierName = "ООО ХимТорг", Notes = "", Purpose = "Для производства" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 12, 13, 0, 0), OperationType = "Приход", ReagentName = "Ацетон", Quantity = 200, UnitSymbol = "л", BatchNumber = "П-005", DocumentNumber = "НП-005", SupplierName = "ООО Реактив", Notes = "Технический", Purpose = "Для очистки" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 15, 10, 0, 0), OperationType = "Приход", ReagentName = "Вода дистиллированная", Quantity = 500, UnitSymbol = "л", BatchNumber = "П-006", DocumentNumber = "НП-006", SupplierName = "ООО ХимТорг", Notes = "", Purpose = "Для лаборатории" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 20, 9, 15, 0), OperationType = "Приход", ReagentName = "Гидроксид натрия", Quantity = 60, UnitSymbol = "кг", BatchNumber = "П-008", DocumentNumber = "НП-008", SupplierName = "ЗАО ХимПром", Notes = "", Purpose = "Для производства" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 25, 11, 0, 0), OperationType = "Приход", ReagentName = "Этанол", Quantity = 40, UnitSymbol = "л", BatchNumber = "П-009", DocumentNumber = "НП-009", SupplierName = "ООО АгроХим", Notes = "95%", Purpose = "Для дезинфекции" },
                new OperationItem { OperationDate = new DateTime(2026, 6, 1, 10, 0, 0), OperationType = "Приход", ReagentName = "Аммиак водный", Quantity = 40, UnitSymbol = "л", BatchNumber = "П-004", DocumentNumber = "НП-004", SupplierName = "ООО Реактив", Notes = "", Purpose = "Для лаборатории" },
                new OperationItem { OperationDate = new DateTime(2026, 6, 5, 13, 15, 0), OperationType = "Приход", ReagentName = "Кислота азотная", Quantity = 25, UnitSymbol = "л", BatchNumber = "П-007", DocumentNumber = "НП-007", SupplierName = "ПАО НефтеХим", Notes = "Осторожно!", Purpose = "Для анализа" },
                
                // Расходы
                new OperationItem { OperationDate = new DateTime(2026, 5, 12, 8, 30, 0), OperationType = "Расход", ReagentName = "Соляная кислота", Quantity = 10, UnitSymbol = "л", BatchNumber = "П-001", DocumentNumber = "Р-001", SupplierName = "", Notes = "", Purpose = "Для производства" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 16, 10, 15, 0), OperationType = "Расход", ReagentName = "Натрий хлористый", Quantity = 25, UnitSymbol = "кг", BatchNumber = "П-002", DocumentNumber = "Р-002", SupplierName = "", Notes = "", Purpose = "На анализ" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 2, 14, 0, 0), OperationType = "Расход", ReagentName = "Серная кислота", Quantity = 5, UnitSymbol = "л", BatchNumber = "П-003", DocumentNumber = "Р-003", SupplierName = "", Notes = "", Purpose = "Для опытов" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 14, 9, 45, 0), OperationType = "Расход", ReagentName = "Ацетон", Quantity = 30, UnitSymbol = "л", BatchNumber = "П-005", DocumentNumber = "Р-005", SupplierName = "", Notes = "", Purpose = "Для очистки" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 17, 13, 20, 0), OperationType = "Расход", ReagentName = "Вода дистиллированная", Quantity = 100, UnitSymbol = "л", BatchNumber = "П-006", DocumentNumber = "Р-006", SupplierName = "", Notes = "", Purpose = "Для промывки" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 21, 10, 30, 0), OperationType = "Расход", ReagentName = "Гидроксид натрия", Quantity = 10, UnitSymbol = "кг", BatchNumber = "П-008", DocumentNumber = "Р-008", SupplierName = "", Notes = "", Purpose = "Для нейтрализации" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 23, 9, 0, 0), OperationType = "Расход", ReagentName = "Этанол", Quantity = 8, UnitSymbol = "л", BatchNumber = "П-009", DocumentNumber = "Р-009", SupplierName = "", Notes = "", Purpose = "Для дезинфекции" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 8, 11, 30, 0), OperationType = "Расход", ReagentName = "Аммиак водный", Quantity = 15, UnitSymbol = "л", BatchNumber = "П-004", DocumentNumber = "Р-004", SupplierName = "", Notes = "", Purpose = "На исследования" },
                new OperationItem { OperationDate = new DateTime(2026, 5, 19, 15, 0, 0), OperationType = "Расход", ReagentName = "Кислота азотная", Quantity = 5, UnitSymbol = "л", BatchNumber = "П-007", DocumentNumber = "Р-007", SupplierName = "", Notes = "", Purpose = "На анализ" },
                new OperationItem { OperationDate = new DateTime(2026, 6, 3, 9, 0, 0), OperationType = "Расход", ReagentName = "Соляная кислота", Quantity = 12, UnitSymbol = "л", BatchNumber = "П-001", DocumentNumber = "Р-011", SupplierName = "", Notes = "", Purpose = "Для производства" },
                new OperationItem { OperationDate = new DateTime(2026, 6, 4, 14, 0, 0), OperationType = "Расход", ReagentName = "Серная кислота", Quantity = 7, UnitSymbol = "л", BatchNumber = "П-003", DocumentNumber = "Р-012", SupplierName = "", Notes = "", Purpose = "Для опытов" },
                new OperationItem { OperationDate = new DateTime(2026, 6, 6, 10, 30, 0), OperationType = "Расход", ReagentName = "Ацетон", Quantity = 20, UnitSymbol = "л", BatchNumber = "П-005", DocumentNumber = "Р-013", SupplierName = "", Notes = "", Purpose = "Для очистки" }
            };
        }

        private void BtnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadOperations();
        }

        private void CmbFilterType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadOperations();
        }

        private void DpStartDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadOperations();
        }

        private void DpEndDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadOperations();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (cmbFilterType != null)
                cmbFilterType.SelectedIndex = 0;
            if (dpStartDate != null)
                dpStartDate.SelectedDate = DateTime.Now.AddMonths(-1);
            if (dpEndDate != null)
                dpEndDate.SelectedDate = DateTime.Now;

            LoadOperations();
        }
    }

    // Класс для хранения данных операции
    public class OperationItem
    {
        public DateTime OperationDate { get; set; }
        public string OperationType { get; set; }
        public string ReagentName { get; set; }
        public decimal Quantity { get; set; }
        public string UnitSymbol { get; set; }
        public string BatchNumber { get; set; }
        public string DocumentNumber { get; set; }
        public string SupplierName { get; set; }
        public string Notes { get; set; }
        public string Purpose { get; set; }
    }
}