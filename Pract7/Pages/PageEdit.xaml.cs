using Pract7;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pract8.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageEdit.xaml
    /// </summary>
    public partial class PageEdit : Page
    {
        private ObservableCollection<Pacient> _oldPacList;
        private Pacient _oldPac;
        private Pacient? _newPac;

        public PageEdit(ObservableCollection<Pacient> PacList, Pacient? pac = null)
        {         
            _newPac = pac;
            _oldPac = pac == null ? new Pacient() : new Pacient
            {
                Name = pac.Name,
                LastName = pac.LastName,
                MiddleName = pac.MiddleName,
                Birthday = pac.Birthday,
                PhoneNumber = pac.PhoneNumber,
            };
            _oldPacList = PacList; 
            DataContext = _oldPac;
            InitializeComponent();
            
        }
        private void editBut_Click(object sender, RoutedEventArgs e)
        {
            if (_newPac == null)
            {
                _oldPacList.Add(_oldPac);
                backBut_Click(sender, e);
                return;
            }
            _newPac.LastName = _oldPac.LastName;
            _newPac.Name = _oldPac.Name;
            _newPac.MiddleName = _oldPac.MiddleName;
            _newPac.Birthday = _oldPac.Birthday;
            _newPac.PhoneNumber = _oldPac.PhoneNumber;
            backBut_Click(sender, e);
        }
        private void resetBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageCreate());
        }

        private void backBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
