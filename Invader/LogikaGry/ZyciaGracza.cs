
using System.Windows;

namespace Invader
{
    public partial class GraStrona
    {
        private void StracZycie()
        {
            if (_graZakonczona)
                return;

            zyciaGracza--;

            ZyciaGracza.Content = "ŻYCIA: " + zyciaGracza;

            if (zyciaGracza <= 0)
            {
                _graZakonczona = true;

                _timerPociskow?.Stop();
                _timerStrzalowPrzeciwnika?.Stop();
                _timerRuchuPociskowPrzeciwnika?.Stop();
                _timerRuchuWieluPrzeciwnikow?.Stop();
                _timerRespawnuWielu?.Stop();

                MessageBox.Show(
                    "Koniec gry! Twój wynik: " + score,
                    "GAME OVER"
                );

                NavigationService?.Navigate(new MenuStrona());
            }
        }
    }
}
