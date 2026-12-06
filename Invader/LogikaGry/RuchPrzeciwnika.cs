
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Invader
{
    public partial class GraStrona
    {
        private DispatcherTimer _timerRuchuPrzeciwnika;

        private double _kierunekPrzeciwnika = 1;
        private double _predkoscPrzeciwnika = 3;

        private void UruchomRuchPrzeciwnika()
        {
            if (_timerRuchuPrzeciwnika == null)
            {
                _timerRuchuPrzeciwnika = new DispatcherTimer();

                _timerRuchuPrzeciwnika.Interval =
                    TimeSpan.FromMilliseconds(30);

                _timerRuchuPrzeciwnika.Tick += RuchPrzeciwnika;
            }

            _timerRuchuPrzeciwnika.Start();
        }

        private void RuchPrzeciwnika(object sender, EventArgs e)
        {
            if (PrzeciwnikElement == null ||
                PlanszaGry == null ||
                PrzeciwnikElement.Visibility != Visibility.Visible)
                return;

            double x = Canvas.GetLeft(PrzeciwnikElement);

            if (double.IsNaN(x))
                x = 0;

            double szerokosc = PrzeciwnikElement.ActualWidth > 0
                ? PrzeciwnikElement.ActualWidth
                : PrzeciwnikElement.Width;

            double maxX = PlanszaGry.ActualWidth - szerokosc;

            if (maxX <= 0)
                return;

            x += _predkoscPrzeciwnika * _kierunekPrzeciwnika;

            if (x >= maxX)
            {
                x = maxX;
                _kierunekPrzeciwnika = -1;
            }
            else if (x <= 0)
            {
                x = 0;
                _kierunekPrzeciwnika = 1;
            }

            Canvas.SetLeft(PrzeciwnikElement, x);

            double szerokoscLabela = HPPrzeciwnika.ActualWidth;

            Canvas.SetLeft(
                HPPrzeciwnika,
                x + (szerokosc / 2) - (szerokoscLabela / 2)
            );

            Canvas.SetTop(
                HPPrzeciwnika,
                Canvas.GetTop(PrzeciwnikElement) - 30
            );
        }
    }
}
