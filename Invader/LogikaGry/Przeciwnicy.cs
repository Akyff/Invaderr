
using System.Windows;
using System.Windows.Controls;

namespace Invader
{
    public partial class GraStrona
    {
        private Rect? PobierzHitboxPrzeciwnika()
        {
            if (PrzeciwnikElement == null || przeciwnikHP <= 0)
                return null;

            double ex = Canvas.GetLeft(PrzeciwnikElement);
            double ey = Canvas.GetTop(PrzeciwnikElement);

            if (double.IsNaN(ex)) ex = 0;
            if (double.IsNaN(ey)) ey = 0;

            double ew = PrzeciwnikElement.ActualWidth > 0
                ? PrzeciwnikElement.ActualWidth
                : (double.IsNaN(PrzeciwnikElement.Width)
                    ? 50
                    : PrzeciwnikElement.Width);

            double eh = PrzeciwnikElement.ActualHeight > 0
                ? PrzeciwnikElement.ActualHeight
                : (double.IsNaN(PrzeciwnikElement.Height)
                    ? 50
                    : PrzeciwnikElement.Height);

            return new Rect(ex, ey, ew, eh);
        }

        private void ZadajObrazeniaPrzeciwnikowi(int obrazenia)
        {
            if (przeciwnikHP <= 0)
                return;

            przeciwnikHP -= obrazenia;

            if (przeciwnikHP < 0)
                przeciwnikHP = 0;

            HPPrzeciwnika.Content = "HP: " + przeciwnikHP;

            if (przeciwnikHP <= 0 && PrzeciwnikElement != null)
            {
                PrzeciwnikElement.Visibility = Visibility.Collapsed;

                HPPrzeciwnika.Visibility = Visibility.Collapsed;

                DodajPunkty(10);

                _oczekujeNaRespawn = true;

                _timerRespawnu.Stop();
                _timerRespawnu.Start();
            }
        }
    }
}
