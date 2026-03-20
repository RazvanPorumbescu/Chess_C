using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace joc_sah
{
    public class Regina : Piesa
    {
        public Regina(Culoare culoare,int linie, int coloana) 
            : base(culoare, linie, coloana)
        {
        }
        public override bool EsteMutareValida(int linieNoua, int coloanaNoua, Piesa[,] tabla)
        {
            Piesa piesaDest = tabla[linieNoua, coloanaNoua];
            if (piesaDest != null && piesaDest.getCuloare() == this.getCuloare())
            {
               
                return false;
            }
            if (EsteinLimite(linieNoua, coloanaNoua) == false)
                return false;
           if(this.getLinie()==linieNoua && this.getColoana()==coloanaNoua)
                return false;
        
            int dl = Math.Abs(linieNoua - this.getLinie());
            int dc = Math.Abs(coloanaNoua - this.getColoana());
            if(this.getLinie()!=linieNoua && this.getColoana()!=coloanaNoua
                && dl!=dc)
                return false;
            int directieLinie = Math.Sign(linieNoua - this.getLinie());
            int directieColoana = Math.Sign(coloanaNoua - this.getColoana());

            int l = this.getLinie() + directieLinie;
            int c = this.getColoana() + directieColoana;

            while (l != linieNoua || c != coloanaNoua)
            {
                if (tabla[l, c] != null)
                {
                    return false;
                }
                l = l + directieLinie;
                c = c + directieColoana;
            }

            return true;
        }
    }
}
