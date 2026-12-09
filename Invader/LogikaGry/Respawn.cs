
using System;
using System.Windows.Threading;

namespace Invader
{
    public partial class GraStrona
    {
        private DispatcherTimer _timerRespawnuWielu;

        private void UruchomRespawn()
        {
            if (_timerRespawnuWielu == null)
            {
                _timerRespawnuWielu = new DispatcherTimer();

                _timerRespawnuWielu.Interval =
                    TimeSpan.FromSeconds(2);

                _timerRespawnuWielu.Tick += RespawnPrzeciwnika;
            }
        }

        private void ZaplanujRespawnPrzeciwnika()
        {
            if (_graZakonczona)
                return;

            if (_timerRespawnuWielu == null)
                UruchomRespawn();

            if (!_timerRespawnuWielu.IsEnabled)
                _timerRespawnuWielu.Start();
        }

        private void RespawnPrzeciwnika(object sender, EventArgs e)
        {
            if (_graZakonczona)
            {
                _timerRespawnuWielu.Stop();
                return;
            }

            if (_przeciwnicy.Count < MaksymalnaLiczbaPrzeciwnikow)
            {
                DodajPrzeciwnika();
            }

            _timerRespawnuWielu.Stop();
        }

        private void DodajPoczatkowychPrzeciwnikow()
        {
            for (int i = 0; i < 3; i++)
            {
                DodajPrzeciwnika();
            }
        }
    }
}
