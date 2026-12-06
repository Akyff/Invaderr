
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

            UruchomRuchPrzeciwnika();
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
            _timerRuchuPrzeciwnika?.Stop();
        }
    }
}
