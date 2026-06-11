using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// ИСПРАВЛЕНО: Views → Vives
namespace ChemicalWarehouseWPF1.Vives
{
    public partial class ReagentsView : Page
    {
        private readonly ChemicalWarehouseDBEntities3 _db;

        public ReagentsView()
        {
            InitializeComponent();
            _db = new ChemicalWarehouseDBEntities3();
            Loaded += (s, e) => LoadReagents();
        }

        private void LoadReagents()
        {
            try
            {
                var data = _db.Reagents
                    .Where(r => r.IsActive == true)
                    .Select(r => new ReagentViewModel
                    {
                        ReagentID = r.ReagentID,
                        ReagentCode = r.ReagentCode ?? "",
                        ReagentName = r.ReagentName ?? "",
                        ChemicalFormula = r.ChemicalFormula ?? "",
                        CASNumber = r.CASNumber ?? "",
                        TypeName = r.ReagentTypes.TypeName,
                        HazardClass = r.HazardClasses.ClassName,
                        UnitSymbol = r.UnitsOfMeasure.UnitSymbol,
                        MinStockLevel = r.MinStockLevel,
                        MaxStockLevel = r.MaxStockLevel,
                        IsActive = r.IsActive ?? true
                    }).ToList();

                dgReagents.ItemsSource = data;
                txtCount.Text = data.Count.ToString();
                txtStatus.Text = data.Count > 0 ? $"Загружено: {data.Count}" : "Нет данных";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = txtSearch.Text?.Trim().ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadReagents();
                return;
            }

            try
            {
                var data = _db.Reagents
                    .Where(r => r.IsActive == true &&
                               (r.ReagentCode.ToLower().Contains(searchText) ||
                                r.ReagentName.ToLower().Contains(searchText) ||
                                (r.ChemicalFormula != null && r.ChemicalFormula.ToLower().Contains(searchText)) ||
                                (r.CASNumber != null && r.CASNumber.ToLower().Contains(searchText))))
                    .Select(r => new ReagentViewModel
                    {
                        ReagentID = r.ReagentID,
                        ReagentCode = r.ReagentCode ?? "",
                        ReagentName = r.ReagentName ?? "",
                        ChemicalFormula = r.ChemicalFormula ?? "",
                        CASNumber = r.CASNumber ?? "",
                        TypeName = r.ReagentTypes.TypeName,
                        HazardClass = r.HazardClasses.ClassName,
                        UnitSymbol = r.UnitsOfMeasure.UnitSymbol,
                        MinStockLevel = r.MinStockLevel,
                        MaxStockLevel = r.MaxStockLevel,
                        IsActive = r.IsActive ?? true
                    }).ToList();

                dgReagents.ItemsSource = data;
                txtCount.Text = data.Count.ToString();
                txtStatus.Text = $"Найдено: {data.Count} записей";
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"Ошибка поиска: {ex.Message}";
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadReagents();
        private void BtnAdd_Click(object sender, RoutedEventArgs e) => ShowDialog(null);
        private void BtnEdit_Click(object sender, RoutedEventArgs e) => Edit();
        private void DgReagents_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Edit();

        private void Edit()
        {
            if (dgReagents.SelectedItem is ReagentViewModel sel)
                ShowDialog(_db.Reagents.Find(sel.ReagentID));
        }

        private void ShowDialog(Reagents reagent)
        {
            var dlg = new ReagentDialog(_db, reagent) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true) LoadReagents();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!(dgReagents.SelectedItem is ReagentViewModel sel)) return;

            if (MessageBox.Show($"Удалить '{sel.ReagentName}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var r = _db.Reagents.Find(sel.ReagentID);
                if (r == null) return;

                if (_db.ReagentBatches.Any(b => b.ReagentID == sel.ReagentID))
                    r.IsActive = false;
                else
                    _db.Reagents.Remove(r);

                _db.SaveChanges();
                LoadReagents();
            }
        }

        private void DgReagents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnEdit.IsEnabled = dgReagents.SelectedItem != null;
            btnDelete.IsEnabled = dgReagents.SelectedItem != null;
        }
    }

    public class ReagentViewModel
    {
        public int ReagentID { get; set; }
        public string ReagentCode { get; set; }
        public string ReagentName { get; set; }
        public string ChemicalFormula { get; set; }
        public string CASNumber { get; set; }
        public string TypeName { get; set; }
        public string HazardClass { get; set; }
        public string UnitSymbol { get; set; }
        public decimal? MinStockLevel { get; set; }
        public decimal? MaxStockLevel { get; set; }
        public bool IsActive { get; set; }
    }
}