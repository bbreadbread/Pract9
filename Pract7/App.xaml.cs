using Pract8;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Pract7
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static MainViewModel ViewModel { get; } = new();

    }

}
