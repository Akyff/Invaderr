
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Invader
{
    public partial class GraStrona
    {
        private DispatcherTimer _timerRuchuWieluPrzeciwnikow;

        private void UruchomRuchPrzeciwnikow()
        {
            if (_timerRuchuWieluPrzeciwnikow == null)
            {
                _timerRuchuWieluPrzeciwnikow =
                    new DispatcherTimer();

                _timerRuchuWieluPrzeciwnikow.Interval =
                    TimeSpan.FromMilliseconds(30);

                _timerRuchuWieluPrzeciwnikow.Tick +=
                    RuchWieluPrzeciwnikow;
            }

            _timerRuchuWieluPrzeciwnikow.Start();
        }

        private void RuchWieluPrzeciwnikow(
            object sender, EventArgs e)
        {
            foreach (PrzeciwnikDane p in _przeciwnicy)
            {
                double x = Canvas.GetLeft(p.Wyglad);

                double maxX =
                    PlanszaGry.ActualWidth - p.Wyglad.Width;

                if (maxX <= 0)
                    continue;

                x += p.Predkosc * p.Kierunek;

                if (x >= maxX)
                {
                    x = maxX;
                    p.Kierunek = -1;
                }
                else if (x <= 0)
                {
                    x = 0;
                    p.Kierunek = 1;
                }

                Canvas.SetLeft(p.Wyglad, x);
                Canvas.SetLeft(p.HPLabel, x - 12);
            }
        }
    }
}
