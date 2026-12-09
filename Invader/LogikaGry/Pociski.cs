
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Shapes;

namespace Invader
{
    public partial class GraStrona
    {
        private void Strzel()
        {
            if (_graZakonczona ||
                GraczElement == null ||
                PlanszaGry == null ||
                PociskWzorzec == null)
                return;

            Rectangle pocisk = (Rectangle)XamlReader.Parse(
                XamlWriter.Save(PociskWzorzec)
            );

            pocisk.Name = null;
            pocisk.Visibility = Visibility.Visible;

            double gx = Canvas.GetLeft(GraczElement);
            double gy = Canvas.GetTop(GraczElement);

            if (double.IsNaN(gx)) gx = 0;
            if (double.IsNaN(gy)) gy = 0;

            double gw = GraczElement.ActualWidth > 0
                ? GraczElement.ActualWidth
                : GraczElement.Width;

            double pw = pocisk.Width > 0 ? pocisk.Width : 10;
            double ph = pocisk.Height > 0 ? pocisk.Height : 20;

            Canvas.SetLeft(
                pocisk,
                gx + (gw / 2.0) - (pw / 2.0)
            );

            Canvas.SetTop(pocisk, gy - ph);

            PlanszaGry.Children.Add(pocisk);
            _pociski.Add(pocisk);
        }

        private void RuchPociskow(object sender, EventArgs e)
        {
            if (_graZakonczona)
                return;

            for (int i = _pociski.Count - 1; i >= 0; i--)
            {
                Rectangle pocisk = _pociski[i];

                double py = Canvas.GetTop(pocisk);

                if (double.IsNaN(py)) py = 0;

                py -= predkoscPocisku;
                Canvas.SetTop(pocisk, py);

                double px = Canvas.GetLeft(pocisk);

                if (double.IsNaN(px)) px = 0;

                double pw = pocisk.ActualWidth > 0
                    ? pocisk.ActualWidth
                    : (double.IsNaN(pocisk.Width) ? 10 : pocisk.Width);

                double ph = pocisk.ActualHeight > 0
                    ? pocisk.ActualHeight
                    : (double.IsNaN(pocisk.Height) ? 20 : pocisk.Height);

                Rect hitboxPocisku = new Rect(px, py, pw, ph);

                bool trafiony = false;

                for (int j = _przeciwnicy.Count - 1; j >= 0; j--)
                {
                    PrzeciwnikDane przeciwnik = _przeciwnicy[j];

                    double ex = Canvas.GetLeft(przeciwnik.Wyglad);
                    double ey = Canvas.GetTop(przeciwnik.Wyglad);

                    double ew = przeciwnik.Wyglad.ActualWidth > 0
                        ? przeciwnik.Wyglad.ActualWidth
                        : przeciwnik.Wyglad.Width;

                    double eh = przeciwnik.Wyglad.ActualHeight > 0
                        ? przeciwnik.Wyglad.ActualHeight
                        : przeciwnik.Wyglad.Height;

                    Rect hitboxPrzeciwnika =
                        new Rect(ex, ey, ew, eh);

                    if (hitboxPocisku.IntersectsWith(hitboxPrzeciwnika))
                    {
                        UsunPocisk(i);

                        ZadajObrazeniaWieluPrzeciwnikom(
                            przeciwnik, 10
                        );

                        trafiony = true;
                        break;
                    }
                }

                if (trafiony)
                    continue;

                if (py + ph < 0)
                {
                    UsunPocisk(i);
                }
            }
        }

        private void UsunPocisk(int indeks)
        {
            if (indeks < 0 || indeks >= _pociski.Count)
                return;

            Rectangle pocisk = _pociski[indeks];

            PlanszaGry.Children.Remove(pocisk);
            _pociski.RemoveAt(indeks);
        }
    }
}
