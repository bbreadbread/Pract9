using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Pract8
{
	public class Pacient : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _name = string.Empty;
        private string _lastName = string.Empty;
        private string _middleName = string.Empty;
        private string _birthday = string.Empty;
        private string _lastAppointment = string.Empty;
        private string _lastDoctor = string.Empty;
        private string _diagnosis = string.Empty;
        private string _recomendations = string.Empty;
        private string _phoneNumber = string.Empty;
        private ObservableCollection<AppointmentStory> _appointmentStories = new ObservableCollection<AppointmentStory>();

        public string Id { get => _id; set => _id = value; }
        public ObservableCollection<AppointmentStory> AppointmentStories 
        { 
            get => _appointmentStories; 
            set
            {
                if (_appointmentStories != value)
                {
                    _appointmentStories = value;
                    OnPropertyChanged();
                }
            }
        }
        public string PhoneNumber { get => _phoneNumber; set { _phoneNumber = value; OnPropertyChanged(); } }
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(); } }
        public string MiddleName { get => _middleName; set { _middleName = value; OnPropertyChanged(); } }
        public string Birthday { get => _birthday; set { _birthday = value; OnPropertyChanged(); } }
        public string LastAppointment { get => _lastAppointment; set { _lastAppointment = value; OnPropertyChanged(); } }
        public string LastDoctor { get => _lastDoctor; set { _lastDoctor = value; OnPropertyChanged(); } }
        public string Diagnosis { get => _diagnosis; set { _diagnosis = value; OnPropertyChanged(); } }
        public string Recomendations { get => _recomendations; set { _recomendations = value; OnPropertyChanged(); } }
        
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
	
