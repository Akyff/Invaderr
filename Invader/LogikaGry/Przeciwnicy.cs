
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Invader
{
    public partial class GraStrona
    {
        private class PrzeciwnikDane
        {
            public Rectangle Wyglad;
            public Label HPLabel;

            public int HP = 100;
            public double Kierunek = 1;
            public double Predkosc = 2;
        }

        private readonly List<PrzeciwnikDane> _przeciwnicy =
            new List<PrzeciwnikDane>();

        private readonly Random _losowaniePrzeciwnikow =
            new Random();

        private const int MaksymalnaLiczbaPrzeciwnikow = 5;

        private void DodajPrzeciwnika()
        {
            if (PlanszaGry == null)
                return;

            if (_przeciwnicy.Count >= MaksymalnaLiczbaPrzeciwnikow)
                return;

            Rectangle wyglad = new Rectangle
            {
                Width = 51,
                Height = 50,
                Fill = Brushes.Red,
                Stroke = Brushes.Black
            };

            Label hpLabel = new Label
            {
                Content = "HP: 100",
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                Width = 75,
                HorizontalContentAlignment =
                    HorizontalAlignment.Center
            };

            double maxX = Math.Max(
                0,
                PlanszaGry.ActualWidth - wyglad.Width
            );

            double x = _losowaniePrzeciwnikow.Next(
                0,
                Math.Max(1, (int)maxX + 1)
            );

            double y = _losowaniePrzeciwnikow.Next(70, 160);

            PrzeciwnikDane przeciwnik = new PrzeciwnikDane
            {
                Wyglad = wyglad,
                HPLabel = hpLabel,
                HP = 100,
                Kierunek =
                    _losowaniePrzeciwnikow.Next(0, 2) == 0 ? -1 : 1,
                Predkosc =
                    _losowaniePrzeciwnikow.Next(1, 4)
            };

            Canvas.SetLeft(wyglad, x);
            Canvas.SetTop(wyglad, y);

            Canvas.SetLeft(hpLabel, x - 12);
            Canvas.SetTop(hpLabel, y - 28);

            PlanszaGry.Children.Add(wyglad);
            PlanszaGry.Children.Add(hpLabel);

            _przeciwnicy.Add(przeciwnik);

            AktualizujLiczbePrzeciwnikow();
        }

        private void AktualizujLiczbePrzeciwnikow()
        {
            LiczbaPrzeciwnikow.Content =
                "PRZECIWNICY: " + _przeciwnicy.Count;
        }

        private void ZadajObrazeniaWieluPrzeciwnikom(
            PrzeciwnikDane p, int obrazenia)
        {
            if (p.HP <= 0)
                return;

            p.HP -= obrazenia;

            if (p.HP < 0)
                p.HP = 0;

            p.HPLabel.Content = "HP: " + p.HP;

            if (p.HP == 0)
            {
                PlanszaGry.Children.Remove(p.Wyglad);
                PlanszaGry.Children.Remove(p.HPLabel);

                _przeciwnicy.Remove(p);

                DodajPunkty(10);
                AktualizujLiczbePrzeciwnikow();

                ZaplanujRespawnPrzeciwnika();
            }
        }
    }
}
