using Pract7;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.IO;
using System.Numerics;

namespace Pract8.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageReception.xaml
    /// </summary>
    public partial class PageReception : Page
    {
        private MainViewModel main;

        public AppointmentStory? CopyAppointment { get; set; } = new AppointmentStory();

        private Pacient Pacient;
        Doctor doctor;

        public PageReception(Pacient _pacient, Doctor _doctor)
        {
            InitializeComponent();
            Pacient = _pacient;
            doctor = _doctor;
            DataContext = _pacient;
        }
        private void RecepBut_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Pacient.Diagnosis) ||
         string.IsNullOrWhiteSpace(Pacient.Recomendations))
            {
                MessageBox.Show("Заполните диагноз и рекомендации");
                return;
            }

            Pacient.AppointmentStories.Add(new AppointmentStory
            {
                Date = DateTime.Now.ToString("dd.MM.yyyy"),
                DoctorId = doctor.Id.ToString(),
                Diagnosis = Pacient.Diagnosis,
                Recomendations = Pacient.Recomendations
            });

            Pacient.LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
            Pacient.LastDoctor = doctor.Id.ToString();

            string filePath = Path.Combine("Data", $"P_{Pacient.Id}.json");
            File.WriteAllText(filePath, JsonSerializer.Serialize(Pacient,
                                  new JsonSerializerOptions { WriteIndented = true }));

            MessageBox.Show("Приём сохранён");
            NavigationService.GoBack();
        }
        private void backBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
