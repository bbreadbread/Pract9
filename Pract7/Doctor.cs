using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Pract8
{
    public class Doctor : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _name = string.Empty;
        private string _lastName = string.Empty;
        private string _middleName = string.Empty;
        private string _specialisation = string.Empty;
        private string _password = string.Empty;

        public string Id { get => _id; set => _id = value;  }
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(); } }
        public string MiddleName { get => _middleName; set { _middleName = value; OnPropertyChanged(); } }
        public string Specialisation { get => _specialisation; set { _specialisation = value; OnPropertyChanged(); } }
        public string Password { get => _password; set { _password = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

