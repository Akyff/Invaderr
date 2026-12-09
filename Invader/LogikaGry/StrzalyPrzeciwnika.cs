
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Invader
{
    public partial class GraStrona
    {
        private readonly List<Rectangle> _pociskiPrzeciwnika =
            new List<Rectangle>();

        private DispatcherTimer _timerStrzalowPrzeciwnika;
        private DispatcherTimer _timerRuchuPociskowPrzeciwnika;

        private double _predkoscPociskuPrzeciwnika = 5;

        private void UruchomStrzelaniePrzeciwnikow()
        {
            if (_timerStrzalowPrzeciwnika == null)
            {
                _timerStrzalowPrzeciwnika =
                    new DispatcherTimer();

                _timerStrzalowPrzeciwnika.Interval =
                    TimeSpan.FromSeconds(1.5);

                _timerStrzalowPrzeciwnika.Tick +=
                    StrzelaniePrzeciwnikow;
            }

            if (_timerRuchuPociskowPrzeciwnika == null)
            {
                _timerRuchuPociskowPrzeciwnika =
                    new DispatcherTimer();

                _timerRuchuPociskowPrzeciwnika.Interval =
                    TimeSpan.FromMilliseconds(16);

                _timerRuchuPociskowPrzeciwnika.Tick +=
                    RuchPociskowPrzeciwnika;
            }

            _timerStrzalowPrzeciwnika.Start();
            _timerRuchuPociskowPrzeciwnika.Start();
        }

        private void StrzelaniePrzeciwnikow(
            object sender, EventArgs e)
        {
            if (_graZakonczona ||
                _przeciwnicy.Count == 0)
                return;

            // Losujemy przeciwnika, który odda strzał
            int indeks = _losowaniePrzeciwnikow.Next(
                _przeciwnicy.Count
            );

            PrzeciwnikDane przeciwnik =
                _przeciwnicy[indeks];

            Rectangle pocisk = new Rectangle
            {
                Width = 10,
                Height = 20,
                Fill = Brushes.Orange,
                Stroke = Brushes.DarkRed
            };

            double x = Canvas.GetLeft(przeciwnik.Wyglad);
            double y = Canvas.GetTop(przeciwnik.Wyglad);

            Canvas.SetLeft(
                pocisk,
                x + przeciwnik.Wyglad.Width / 2 - 5
            );

            Canvas.SetTop(
                pocisk,
                y + przeciwnik.Wyglad.Height
            );

            PlanszaGry.Children.Add(pocisk);
            _pociskiPrzeciwnika.Add(pocisk);
        }

        private void RuchPociskowPrzeciwnika(
            object sender, EventArgs e)
        {
            if (_graZakonczona)
                return;

            for (int i = _pociskiPrzeciwnika.Count - 1;
                 i >= 0; i--)
            {
                Rectangle pocisk = _pociskiPrzeciwnika[i];

                double x = Canvas.GetLeft(pocisk);
                double y = Canvas.GetTop(pocisk);

                y += _predkoscPociskuPrzeciwnika;

                Canvas.SetTop(pocisk, y);

                Rect hitboxPocisku = new Rect(
                    x, y,
                    pocisk.Width,
                    pocisk.Height
                );

                Rect hitboxGracza = new Rect(
                    Canvas.GetLeft(GraczElement),
                    Canvas.GetTop(GraczElement),
                    GraczElement.ActualWidth > 0
                        ? GraczElement.ActualWidth
                        : GraczElement.Width,
                    GraczElement.ActualHeight > 0
                        ? GraczElement.ActualHeight
                        : GraczElement.Height
                );

                if (hitboxPocisku.IntersectsWith(hitboxGracza))
                {
                    UsunPociskPrzeciwnika(i);
                    StracZycie();
                    continue;
                }

                if (y > PlanszaGry.ActualHeight)
                {
                    UsunPociskPrzeciwnika(i);
                }
            }
        }

        private void UsunPociskPrzeciwnika(int indeks)
        {
            if (indeks < 0 ||
                indeks >= _pociskiPrzeciwnika.Count)
                return;

            Rectangle pocisk = _pociskiPrzeciwnika[indeks];

            PlanszaGry.Children.Remove(pocisk);
            _pociskiPrzeciwnika.RemoveAt(indeks);
        }
    }
}
