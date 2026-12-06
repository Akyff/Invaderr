
using System;
using System.Windows;
using System.Windows.Controls;

namespace Invader
{
    public partial class GraStrona
    {
        private void RespawnPrzeciwnika(object sender, EventArgs e)
        {
            _timerRespawnu.Stop();

            if (PrzeciwnikElement == null || PlanszaGry == null)
                return;

            double szerokosc = PrzeciwnikElement.ActualWidth > 0
                ? PrzeciwnikElement.ActualWidth
                : PrzeciwnikElement.Width;

            if (PlanszaGry.ActualWidth <= szerokosc)
            {
                _oczekujeNaRespawn = true;
                return;
            }

            double maxX = PlanszaGry.ActualWidth - szerokosc;

            double nowyX = _losowanie.Next(
                0,
                Math.Max(1, (int)maxX + 1)
            );

            przeciwnikHP = 100;
            _oczekujeNaRespawn = false;

            Canvas.SetLeft(PrzeciwnikElement, nowyX);
            Canvas.SetTop(PrzeciwnikElement, 103);

            HPPrzeciwnika.Content = "HP: 100";
            HPPrzeciwnika.Visibility = Visibility.Visible;

            PrzeciwnikElement.Visibility = Visibility.Visible;
        }
    }
}
