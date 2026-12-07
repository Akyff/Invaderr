
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Invader
{
    public partial class GraStrona
    {
        private void Okno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Escape)
            {
                ObsluzKlawisz(e);
            }
        }

        public void ObsluzKlawisz(KeyEventArgs e)
        {
            if (GraczElement == null || PlanszaGry == null)
                return;
            if (_graZakonczona)
                return;

            double x = Canvas.GetLeft(GraczElement);
            double y = Canvas.GetTop(GraczElement);

            if (double.IsNaN(x)) x = 0;
            if (double.IsNaN(y)) y = 0;

            switch (e.Key)
            {
                case Key.Up:
                    y -= predkosc;
                    break;

                case Key.Down:
                    y += predkosc;
                    break;

                case Key.Left:
                    x -= predkosc;
                    break;

                case Key.Right:
                    x += predkosc;
                    break;

                case Key.Space:
                    Strzel();
                    break;

                default:
                    return;
            }

            double maxX = Math.Max(
                0,
                PlanszaGry.ActualWidth - GraczElement.ActualWidth
            );

            double maxY = Math.Max(
                0,
                PlanszaGry.ActualHeight - GraczElement.ActualHeight
            );

            x = Ogranicz(x, 0, maxX);
            y = Ogranicz(y, 0, maxY);

            Canvas.SetLeft(GraczElement, x);
            Canvas.SetTop(GraczElement, y);
        }

        private double Ogranicz(double wartosc, double min, double max)
        {
            if (wartosc < min) return min;
            if (wartosc > max) return max;

            return wartosc;
        }
    }
}
