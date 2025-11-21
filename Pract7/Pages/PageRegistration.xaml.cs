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

namespace Pract8.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageRegistration.xaml
    /// </summary>
    public partial class PageRegistration : Page
    {
        private MainViewModel main;
        public PageRegistration()
        {
            main = new MainViewModel();
            DataContext = main;
            InitializeComponent();            
        }

        private void RegBut_Click(object sender, RoutedEventArgs e)
        {
            var d = main.NewDoctor;
            string pas = regPasBox.Password;
            string pas2 = regConfirmBox.Password;

            if (string.IsNullOrWhiteSpace(d.Name) ||
                string.IsNullOrWhiteSpace(d.LastName) ||
                string.IsNullOrWhiteSpace(d.Specialisation) ||
                string.IsNullOrWhiteSpace(pas) ||
                pas != pas2)
            {
                MessageBox.Show("Заполните все поля и убедитесь, что пароли совпадают");
                return;
            }

            string fileId = GenerateId(0);
            string fileName = $"D_{fileId}.json";
            string filePath = Path.Combine("Data", fileName);

            d.Password = pas;

            var opt = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filePath, JsonSerializer.Serialize(d, opt));

            MessageBox.Show($"Врач зарегистрирован.\nID: {fileId}");
            NavigationService.GoBack();
        }

        private void backBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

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
