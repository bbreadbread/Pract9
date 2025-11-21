using Pract7;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Pract8.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageMainScreen.xaml
    /// </summary>
    public partial class PageMainScreen : Page
    {
        public Doctor CurrentDoctor { get; set; }

        public static ObservableCollection<Pacient> Patients { get; set; } = new();
        public Pacient? SelectedPatient { get; set; }

        public PageMainScreen()
        {
            InitializeComponent();
            DataContext = this;
            LoadPatients();
        }

        public static void LoadPatients()
        {
            Patients.Clear();
            if (!Directory.Exists("Data")) return;

            foreach (var file in Directory.GetFiles("Data", "P_*.json"))
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var p = JsonSerializer.Deserialize<Pacient>(json);
                    if (p != null) Patients.Add(p);
                }
                catch { }
            }       
        }
        private void CreatePatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageCreate());
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Не выбран пациент"); return;
            }

            NavigationService.Navigate(new PageEdit(Patients, SelectedPatient));
        }
        
        private void StartVisit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Сначала выберите пациента из списка");
                return;
            }
            NavigationService.Navigate(new PageReception(SelectedPatient, CurrentDoctor));
        }

        private void backBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

    }
}
