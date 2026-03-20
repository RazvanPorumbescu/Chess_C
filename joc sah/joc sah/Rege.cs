using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace joc_sah
{
    public class Rege : Piesa
    {
        public Rege(Culoare culoare, int linie, int coloana) : base(culoare, linie, coloana)
        {
        }

        public override bool EsteMutareValida(int linieNoua, int coloanaNoua, Piesa[,] tabla)
        {
            if (EsteinLimite(linieNoua, coloanaNoua) == false)
            {
                return false;
            }

            int dl = Math.Abs(linieNoua - this.getLinie());
            int dc = Math.Abs(coloanaNoua - this.getColoana());

            if (dl <= 1 && dc <= 1)
            {
                if (dl == 0 && dc == 0)
                {
                    return false;
                }

                Piesa piesaDestinatie = tabla[linieNoua, coloanaNoua];
                if (piesaDestinatie != null)
                {
                    if (piesaDestinatie.getCuloare() == this.getCuloare())
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }
    }
}
