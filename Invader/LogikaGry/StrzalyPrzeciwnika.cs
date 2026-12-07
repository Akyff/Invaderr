
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Invader
{
    public partial class GraStrona
    {
        private DispatcherTimer _timerStrzalowPrzeciwnika;

        private readonly List<Rectangle> _pociskiPrzeciwnika =
            new List<Rectangle>();

        private DispatcherTimer _timerRuchuPociskowPrzeciwnika;

        private double _predkoscPociskuPrzeciwnika = 5;

        private void StrzelaniePrzeciwnika(object sender, EventArgs e)
        {
            if (_graZakonczona ||
                PrzeciwnikElement == null ||
                PrzeciwnikElement.Visibility != Visibility.Visible)
                return;

            Rectangle pocisk = new Rectangle
            {
                Width = 10,
                Height = 20,
                Fill = System.Windows.Media.Brushes.Orange,
                Stroke = System.Windows.Media.Brushes.DarkRed
            };

            double x = Canvas.GetLeft(PrzeciwnikElement);
            double y = Canvas.GetTop(PrzeciwnikElement);

            Canvas.SetLeft(pocisk, x + PrzeciwnikElement.ActualWidth / 2);
            Canvas.SetTop(pocisk, y + PrzeciwnikElement.ActualHeight);

            PlanszaGry.Children.Add(pocisk);
            _pociskiPrzeciwnika.Add(pocisk);
        }

        private void UruchomRuchPociskowPrzeciwnika()
        {
            if (_timerRuchuPociskowPrzeciwnika == null)
            {
                _timerRuchuPociskowPrzeciwnika =
                    new DispatcherTimer();

                _timerRuchuPociskowPrzeciwnika.Interval =
                    TimeSpan.FromMilliseconds(16);

                _timerRuchuPociskowPrzeciwnika.Tick +=
                    RuchPociskowPrzeciwnika;
            }

            _timerRuchuPociskowPrzeciwnika.Start();
        }

        private void RuchPociskowPrzeciwnika(object sender, EventArgs e)
        {
            if (_graZakonczona)
                return;

            for (int i = _pociskiPrzeciwnika.Count - 1; i >= 0; i--)
            {
                Rectangle pocisk = _pociskiPrzeciwnika[i];

                double y = Canvas.GetTop(pocisk);
                y += _predkoscPociskuPrzeciwnika;

                Canvas.SetTop(pocisk, y);

                Rect hitboxPocisku = new Rect(
                    Canvas.GetLeft(pocisk),
                    y,
                    pocisk.Width,
                    pocisk.Height
                );

                Rect hitboxGracza = new Rect(
                    Canvas.GetLeft(GraczElement),
                    Canvas.GetTop(GraczElement),
                    GraczElement.ActualWidth,
                    GraczElement.ActualHeight
                );

                if (hitboxPocisku.IntersectsWith(hitboxGracza))
                {
                    UsunPociskPrzeciwnika(pocisk);
                    StracZycie();
                    continue;
                }

                if (y > PlanszaGry.ActualHeight)
                {
                    UsunPociskPrzeciwnika(pocisk);
                }
            }
        }

        private void UsunPociskPrzeciwnika(Rectangle pocisk)
        {
            PlanszaGry.Children.Remove(pocisk);
            _pociskiPrzeciwnika.Remove(pocisk);
        }

        private void StracZycie()
        {
            if (_graZakonczona)
                return;

            zyciaGracza--;

            if (zyciaGracza < 0)
                zyciaGracza = 0;

            ZyciaGracza.Content = "ŻYCIA: " + zyciaGracza;

            if (zyciaGracza == 0)
            {
                KoniecGry();
            }
        }

        private void KoniecGry()
        {
            _graZakonczona = true;

            _timerStrzalowPrzeciwnika?.Stop();
            _timerRuchuPociskowPrzeciwnika?.Stop();
            _timerPociskow?.Stop();
            _timerRespawnu?.Stop();
            _timerRuchuPrzeciwnika?.Stop();

            GameOver.Visibility = Visibility.Visible;

            foreach (Rectangle pocisk in _pociskiPrzeciwnika)
                PlanszaGry.Children.Remove(pocisk);

            _pociskiPrzeciwnika.Clear();

            foreach (Rectangle pocisk in _pociski)
                PlanszaGry.Children.Remove(pocisk);

            _pociski.Clear();
        }
    }
}
