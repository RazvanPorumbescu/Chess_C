using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace joc_sah
{
    public class Nebun : Piesa
    {
        public Nebun(Culoare culoare, int linie, int coloana) : base(culoare, linie, coloana)
        {
        }
        public override bool EsteMutareValida(int linieNoua, int coloanaNoua, Piesa[,] tabla)
        {
            if (EsteinLimite(linieNoua, coloanaNoua) == false)
                return false;
            int deltaLinie = Math.Abs(linieNoua - this.getLinie());
            int deltaColoana = Math.Abs(coloanaNoua - this.getColoana());
            if (deltaLinie != deltaColoana || deltaLinie==0)
                return false;
            int directieLinie = Math.Sign(linieNoua - this.getLinie());
            int directieColoana = Math.Sign(coloanaNoua - this.getColoana());
            int l = this.getLinie() + directieLinie;
            int c = this.getColoana() + directieColoana;
            while (l != linieNoua)
            {
                if (tabla[l, c] != null)
                    return false;

                l = directieLinie + l;
                c = directieColoana + c;
            }
            Piesa piesaDestinatie = tabla[linieNoua, coloanaNoua];
            
            if (piesaDestinatie == null)
            
            {
                return true;
               
            }

            if (piesaDestinatie.getCuloare() != this.getCuloare())
            {
                return true;
                
            }
            else
           
            {
                return false;
                
            }
        }
    }
}
