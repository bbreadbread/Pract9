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
    /// Логика взаимодействия для PageLogin.xaml
    /// </summary>
    public partial class PageLogin : Page
    {
        private MainViewModel main;
        private string authPas = string.Empty;
        public PageLogin()
        {
            main = new MainViewModel();
            DataContext = main;
            InitializeComponent();
        }

        private void authAuthBut_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(main.AuthId) || string.IsNullOrWhiteSpace(authPas))
            {
                MessageBox.Show("Введите ID и пароль");
                return;
            }

            string file = Path.Combine("Data", $"D_{main.AuthId}.json");
            if (!File.Exists(file))
            {
                MessageBox.Show("Пользователь не найден");
                return;
            }

            var doc = JsonSerializer.Deserialize<Doctor>(File.ReadAllText(file));
            if (doc == null || doc.Password != authPas)
            {
                MessageBox.Show("Неверный пароль");
                return;
            }
            App.ViewModel.AuthId = doc.Id;
            var screen = new PageMainScreen
            {
                CurrentDoctor = doc  
            };

            var fileName = Path.GetFileNameWithoutExtension(file);

            NavigationService.Navigate(screen);
        }

        private void regBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageRegistration());
        }
        private void AuthPasChanged(object sender, RoutedEventArgs e)
            => authPas = ((PasswordBox)sender).Password;

    }
}
