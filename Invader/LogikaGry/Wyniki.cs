using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invader
{
    public partial class GraStrona
    {
        private void DodajPunkty(int punkty)
        {
            score += punkty;
            Wynik.Content = "Wynik: " + score;
        }
    }
}
