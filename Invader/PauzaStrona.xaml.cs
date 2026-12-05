using System;
using System.Collections.Generic;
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

namespace Invader
{
    /// <summary>
    /// Logika interakcji dla klasy PauzaStrona.xaml
    /// </summary>
    public partial class PauzaStrona : Page
    {
        public PauzaStrona()
        {
            InitializeComponent();
        }

        private void Powrot(object sender, EventArgs e)
        {
            if (NavigationService != null &&
                NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void Powrot_Menu(object sender, EventArgs e)
        {
            NavigationService?.Navigate(new MenuStrona());
        }
    }
}
