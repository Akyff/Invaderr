
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Invader
{
    public partial class GraStrona : Page
    {
        protected Rectangle GraczElement;

        protected double predkosc = 12;
        protected double predkoscPocisku = 12;
        protected int score = 0;
        protected int zyciaGracza = 3;

        private bool _graZakonczona = false;

        private readonly List<Rectangle> _pociski =
            new List<Rectangle>();

        private DispatcherTimer _timerPociskow;

        private readonly Random _losowanie = new Random();

        public GraStrona()
        {
            InitializeComponent();

            GraczElement = Gracz;

            Loaded += GraStrona_Loaded;
            Unloaded += GraStrona_Unloaded;
        }

        private void GraStrona_Loaded(object sender, RoutedEventArgs e)
        {
            var okno = Window.GetWindow(this);

            if (okno != null)
            {
                okno.KeyDown -= Okno_KeyDown;
                okno.KeyDown += Okno_KeyDown;
            }

            if (_graZakonczona)
                return;

            if (_timerPociskow == null)
            {
                _timerPociskow = new DispatcherTimer(
                    DispatcherPriority.Normal,
                    Dispatcher
                );

                _timerPociskow.Interval =
                    TimeSpan.FromMilliseconds(16);

                _timerPociskow.Tick += RuchPociskow;
            }

            _timerPociskow.Start();

            // Przeciwnicy
            UruchomRespawn();
            UruchomRuchPrzeciwnikow();

            if (_przeciwnicy.Count == 0)
            {
                DodajPoczatkowychPrzeciwnikow();
            }

            // Strzelanie przeciwników
            UruchomStrzelaniePrzeciwnikow();
        }

        private void GraStrona_Unloaded(object sender, RoutedEventArgs e)
        {
            var okno = Window.GetWindow(this);

            if (okno != null)
            {
                okno.KeyDown -= Okno_KeyDown;
            }

            _timerPociskow?.Stop();

            _timerRespawnuWielu?.Stop();
            _timerRuchuWieluPrzeciwnikow?.Stop();

            _timerStrzalowPrzeciwnika?.Stop();
            _timerRuchuPociskowPrzeciwnika?.Stop();
        }
    }
}
