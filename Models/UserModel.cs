using System;
using System.ComponentModel;

namespace ChemicalWarehouseWPF1.Models
{
    public class UserModel : INotifyPropertyChanged
    {
        private int _userID;
        private string _username;
        private string _firstName;
        private string _lastName;
        private string _middleName;
        private string _roleName;
        private string _departmentName;
        private bool _isActive;
        private int _roleID;
        private string _passwordHash;
        private string _login;
        private DateTime? _createdDate;
        private DateTime? _lastLoginDate;

        public int UserID
        {
            get => _userID;
            set { _userID = value; OnPropertyChanged(nameof(UserID)); }
        }

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        // Для совместимости с существующим кодом
        public string Login
        {
            get => _login ?? _username;
            set { _login = value; OnPropertyChanged(nameof(Login)); }
        }

        public string PasswordHash
        {
            get => _passwordHash;
            set { _passwordHash = value; OnPropertyChanged(nameof(PasswordHash)); }
        }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string MiddleName
        {
            get => _middleName;
            set { _middleName = value; OnPropertyChanged(nameof(MiddleName)); }
        }

        public string RoleName
        {
            get => _roleName;
            set { _roleName = value; OnPropertyChanged(nameof(RoleName)); }
        }

        public int RoleID
        {
            get => _roleID;
            set { _roleID = value; OnPropertyChanged(nameof(RoleID)); }
        }

        public string DepartmentName
        {
            get => _departmentName;
            set { _departmentName = value; OnPropertyChanged(nameof(DepartmentName)); }
        }

        // Добавлено свойство IsActive
        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(nameof(IsActive)); }
        }

        public DateTime? CreatedDate
        {
            get => _createdDate;
            set { _createdDate = value; OnPropertyChanged(nameof(CreatedDate)); }
        }

        public DateTime? LastLoginDate
        {
            get => _lastLoginDate;
            set { _lastLoginDate = value; OnPropertyChanged(nameof(LastLoginDate)); }
        }

        // Вычисляемые свойства
        public string FullName => string.IsNullOrEmpty(MiddleName)
            ? $"{LastName} {FirstName}".Trim()
            : $"{LastName} {FirstName} {MiddleName}".Trim();

        public string ShortName
        {
            get
            {
                if (string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(FirstName))
                    return Username ?? "Пользователь";

                return $"{LastName} {FirstName[0]}." +
                       (string.IsNullOrEmpty(MiddleName) ? "" : $"{MiddleName[0]}.");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}