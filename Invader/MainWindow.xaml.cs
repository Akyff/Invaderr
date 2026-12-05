using System.Windows;
using System.Windows.Input;

namespace Invader
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigate(new MenuStrona());

            KeyDown += MainWindow_PreviewKeyDown;
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                if (MainFrame.Content is GraStrona)
                {
                    e.Handled = true;
                    MainFrame.Navigate(new PauzaStrona());
                }
            }
        }
    }
}
