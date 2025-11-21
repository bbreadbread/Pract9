using Pract7;
using System;
using System.Collections.Generic;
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
using System.Text.Json.Serialization;

namespace Pract8.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageCreate.xaml
    /// </summary>
    public partial class PageCreate : Page
    {
        private MainViewModel main;
        private string regPas = string.Empty;
        private string regConfirmPas = string.Empty;
        private string authPas = string.Empty;

        public PageCreate()
        {
            InitializeComponent();
            main = App.ViewModel;

            DataContext = main;
            
        }

        private void AddBut_Click(object sender, RoutedEventArgs e)
        {
            var newPatient = main.NewPacient;

            newPatient.LastDoctor = App.ViewModel.CurrentDoctorFileId;
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
            };

            string fileName = $"P_{GenerateId(1)}.json";
            string filePath = Path.Combine("Data", fileName);
            File.WriteAllText(filePath, JsonSerializer.Serialize(newPatient, options));

            MessageBox.Show($"Пациент сохранён в {filePath}");

            PageMainScreen.LoadPatients();
            main.NewPacient = new Pacient();
        }
        private void backBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        private void RegPasChanged(object sender, RoutedEventArgs e)
           => regPas = ((PasswordBox)sender).Password;

        private void RegConfirmChanged(object sender, RoutedEventArgs e)
            => regConfirmPas = ((PasswordBox)sender).Password;

        private void AuthPasChanged(object sender, RoutedEventArgs e)
            => authPas = ((PasswordBox)sender).Password;

        private string GenerateId(int role)
        {
            var rnd = new Random();
            while (true)
            {

                string file;
                int id;

                if (role == 0)
                {
                    id = rnd.Next(10_000, 100_000);
                    file = Path.Combine("Data", $"D_{id}.json");
                }
                else
                {
                    id = rnd.Next(1000_000, 10000_000);
                    file = Path.Combine("Data", $"P_{id}.json");
                }

                if (!File.Exists(file)) return id.ToString();
            }

        }
    }
}
