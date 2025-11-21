using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Pract8
{
    //взяла с видео на ютубе https://www.youtube.com/watch?v=3TU91YoyywQ
    public class MainViewModel : INotifyPropertyChanged
    {
        public string CurrentDoctorFileId { get; set; } = string.Empty;

        private Doctor doctor;
        private Doctor newDoctor;

        private Pacient pacient;
        private Pacient newPacient;
        private string _authId = string.Empty;

        public Doctor Doctor {  get { return doctor; } set { doctor = value;  onPropertyChanged("Doctor"); } }
        public Doctor NewDoctor { get { return newDoctor; } set { newDoctor = value; onPropertyChanged("NewDoctor"); } }
       
        public Pacient Pacient { get { return pacient; } set { pacient = value; onPropertyChanged("Pacient"); } }
        public Pacient NewPacient { get { return newPacient; } set { newPacient = value; onPropertyChanged("NewPacient"); } }

        public string AuthId { get => _authId; set { _authId = value; onPropertyChanged("AuthId"); } }
        public MainViewModel()
        {
            Doctor = new Doctor();
            Pacient = new Pacient();
            NewPacient = new Pacient();
            NewDoctor = new Doctor();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        
        void onPropertyChanged(params string[] propertyNames)
        {
            PropertyChangedEventHandler? handler = PropertyChanged;

            if (handler != null)
            {
                foreach (var property in propertyNames)
                {
                    handler(this, new PropertyChangedEventArgs(property));
                }
            }
        }
    }
}
