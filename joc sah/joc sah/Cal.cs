using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace joc_sah
{
    public class Cal : Piesa
    {
        public Cal(Culoare culoare,int linie, int coloana) : base(culoare, linie, coloana)
        {
        }
        public override bool EsteMutareValida(int linieNoua, int coloanaNoua, Piesa[,]tabla)
        {
            if(EsteinLimite(linieNoua,coloanaNoua)==false)
                return false;
            if (this.getLinie() == linieNoua && this.getColoana() == coloanaNoua)
                return false;
            Piesa piesaDestinatie = tabla[linieNoua, coloanaNoua];
            if (piesaDestinatie != null)
            {
                if (piesaDestinatie.getCuloare() == this.getCuloare())
                    return false;
            }
            int dl=Math.Abs(linieNoua -this.getLinie());
            int dc=Math.Abs(coloanaNoua-this.getColoana());
            bool mutareL1 = false ;
            if (dl == 2 && dc == 1)
            {
                mutareL1 = true;
            }
            bool mutareL2=false;
            if(dl==1 && dc==2)
            {
                mutareL2 = true;
            }
            if (mutareL1 == true || mutareL2 == true)
                return true;
            return false;
        }
    }
}
