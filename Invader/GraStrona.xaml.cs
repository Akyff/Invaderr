
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Invader
{
    public partial class GraStrona : Page
    {
        protected Rectangle GraczElement;
        protected Rectangle PrzeciwnikElement;

        protected double predkosc = 12;
        protected double predkoscPocisku = 12;
        protected int przeciwnikHP = 100;

        protected int score = 0;

        private readonly List<Rectangle> _pociski = new List<Rectangle>();

        private DispatcherTimer _timerPociskow;
        private DispatcherTimer _timerRespawnu;

        private readonly Random _losowanie = new Random();

        private bool _oczekujeNaRespawn = false;

        public GraStrona()
        {
            InitializeComponent();

            GraczElement = Gracz;
            PrzeciwnikElement = Przeciwnik;

            this.Loaded += GraStrona_Loaded;
            this.Unloaded += GraStrona_Unloaded;

            _timerRespawnu = new DispatcherTimer();
            _timerRespawnu.Interval = TimeSpan.FromSeconds(1);
            _timerRespawnu.Tick += RespawnPrzeciwnika;
        }

        private void GraStrona_Loaded(object sender, RoutedEventArgs e)
        {
            var okno = Window.GetWindow(this);

            if (okno != null)
            {
                okno.KeyDown -= Okno_KeyDown;
                okno.KeyDown += Okno_KeyDown;
            }

            if (_timerPociskow == null)
            {
                _timerPociskow = new DispatcherTimer(
                    DispatcherPriority.Normal,
                    this.Dispatcher
                );

                _timerPociskow.Interval =
                    TimeSpan.FromMilliseconds(16);

                _timerPociskow.Tick += RuchPociskow;
            }

            _timerPociskow.Start();

            if (_oczekujeNaRespawn)
            {
                _timerRespawnu.Start();
            }
        }

        private void GraStrona_Unloaded(object sender, RoutedEventArgs e)
        {
            var okno = Window.GetWindow(this);

            if (okno != null)
            {
                okno.KeyDown -= Okno_KeyDown;
            }

            _timerPociskow?.Stop();
            _timerRespawnu?.Stop();
        }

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

        private void Strzel()
        {
            if (GraczElement == null ||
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
            Rect? hitboxPrzeciwnika = PobierzHitboxPrzeciwnika();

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

                if (hitboxPrzeciwnika.HasValue &&
                    hitboxPocisku.IntersectsWith(hitboxPrzeciwnika.Value))
                {
                    UsunPocisk(i);

                    ZadajObrazeniaPrzeciwnikowi(10);

                    hitboxPrzeciwnika = PobierzHitboxPrzeciwnika();

                    continue;
                }

                if (py + ph < 0)
                {
                    UsunPocisk(i);
                }
            }
        }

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

            if (przeciwnikHP <= 0 && PrzeciwnikElement != null)
            {
                przeciwnikHP = 0;

                PrzeciwnikElement.Visibility = Visibility.Collapsed;

                score += 10;
                Wynik.Content = "SCORE: " + score;

                _oczekujeNaRespawn = true;

                _timerRespawnu.Stop();
                _timerRespawnu.Start();
            }
        }

        private void RespawnPrzeciwnika(object sender, EventArgs e)
        {
            _timerRespawnu.Stop();
            _oczekujeNaRespawn = false;

            if (PrzeciwnikElement == null || PlanszaGry == null)
                return;

            double szerokosc = PrzeciwnikElement.ActualWidth > 0
                ? PrzeciwnikElement.ActualWidth
                : PrzeciwnikElement.Width;

            if (PlanszaGry.ActualWidth <= szerokosc)
                return;

            double maxX = PlanszaGry.ActualWidth - szerokosc;

            double nowyX = _losowanie.Next(
                0,
                Math.Max(1, (int)maxX + 1)
            );

            przeciwnikHP = 100;

            Canvas.SetLeft(PrzeciwnikElement, nowyX);
            Canvas.SetTop(PrzeciwnikElement, 50);

            PrzeciwnikElement.Visibility = Visibility.Visible;
        }

        private void UsunPocisk(int indeks)
        {
            Rectangle pocisk = _pociski[indeks];

            PlanszaGry.Children.Remove(pocisk);
            _pociski.RemoveAt(indeks);
        }
    }
}
