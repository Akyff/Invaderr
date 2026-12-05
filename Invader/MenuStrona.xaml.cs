using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Invader
{
    /// <summary>
    /// Logika interakcji dla klasy MenuStrona.xaml
    /// </summary>
    public partial class MenuStrona : Page
    {
        public MenuStrona()
        {
            InitializeComponent();
        }

        public void Przelaczenie(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new GraStrona());
        }
        private void Zamknij(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
