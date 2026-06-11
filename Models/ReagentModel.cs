using System;
using System.ComponentModel;

namespace ChemicalWarehouseWPF1.Models
{
    public class ReagentModel : INotifyPropertyChanged
    {
        private int _reagentID;
        private string _reagentCode;
        private string _reagentName;
        private string _chemicalFormula;
        private string _casNumber;
        private string _typeName;
        private string _hazardClass;
        private string _unitSymbol;
        private decimal? _minStockLevel;
        private decimal? _maxStockLevel;
        private string _storageTemperature;
        private string _storageConditions;
        private bool _isActive;

        public int ReagentID
        {
            get => _reagentID;
            set { _reagentID = value; OnPropertyChanged(nameof(ReagentID)); }
        }

        public string ReagentCode
        {
            get => _reagentCode;
            set { _reagentCode = value; OnPropertyChanged(nameof(ReagentCode)); }
        }

        public string ReagentName
        {
            get => _reagentName;
            set { _reagentName = value; OnPropertyChanged(nameof(ReagentName)); }
        }

        public string ChemicalFormula
        {
            get => _chemicalFormula;
            set { _chemicalFormula = value; OnPropertyChanged(nameof(ChemicalFormula)); }
        }

        public string CASNumber
        {
            get => _casNumber;
            set { _casNumber = value; OnPropertyChanged(nameof(CASNumber)); }
        }

        public string TypeName
        {
            get => _typeName;
            set { _typeName = value; OnPropertyChanged(nameof(TypeName)); }
        }

        public string HazardClass
        {
            get => _hazardClass;
            set { _hazardClass = value; OnPropertyChanged(nameof(HazardClass)); }
        }

        public string UnitSymbol
        {
            get => _unitSymbol;
            set { _unitSymbol = value; OnPropertyChanged(nameof(UnitSymbol)); }
        }

        public decimal? MinStockLevel
        {
            get => _minStockLevel;
            set { _minStockLevel = value; OnPropertyChanged(nameof(MinStockLevel)); }
        }

        public decimal? MaxStockLevel
        {
            get => _maxStockLevel;
            set { _maxStockLevel = value; OnPropertyChanged(nameof(MaxStockLevel)); }
        }

        public string StorageTemperature
        {
            get => _storageTemperature;
            set { _storageTemperature = value; OnPropertyChanged(nameof(StorageTemperature)); }
        }

        public string StorageConditions
        {
            get => _storageConditions;
            set { _storageConditions = value; OnPropertyChanged(nameof(StorageConditions)); }
        }

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(nameof(IsActive)); }
        }

        public string FullInfo => $"{ReagentCode} - {ReagentName}";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}