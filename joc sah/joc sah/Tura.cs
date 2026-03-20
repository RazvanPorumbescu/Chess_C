using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace joc_sah
{
    public class Tura : Piesa
    {
        public Tura(Culoare culoare, int linie, int coloana) : base(culoare, linie, coloana)
        {
        }
        public override bool EsteMutareValida(int linieNoua, int coloanaNoua, Piesa[,]tabla)
        {
            Piesa piesaDest = tabla[linieNoua, coloanaNoua];
            if (piesaDest != null && piesaDest.getCuloare() == this.getCuloare())
            {
                return false;
            }
            if (EsteinLimite(linieNoua, coloanaNoua) == false)
                return false;
            if (this.getLinie() == linieNoua && this.getColoana() == coloanaNoua)
                return false;
            bool esteMutareOrizontala;
            
            if (this.getLinie() == linieNoua && this.getColoana() != coloanaNoua)
                esteMutareOrizontala = true;
            else
                esteMutareOrizontala = false;

            bool esteMutareVerticala;
            
            if(this.getLinie()!=linieNoua && this.getColoana()==coloanaNoua)
                esteMutareVerticala = true;
            else
                esteMutareVerticala = false;
            
            if (esteMutareOrizontala == false && esteMutareVerticala == false)
                return false;
            
            Piesa piesaDestinatie = tabla[linieNoua, coloanaNoua];

            if (piesaDestinatie != null && piesaDestinatie.getCuloare() == this.getCuloare())
                return false;
          
            int dl = Math.Sign(linieNoua - this.getLinie());
            int dc = Math.Sign(coloanaNoua - this.getColoana());

            int l = this.getLinie() + dl;
            int c = this.getColoana() + dc;

            while(l!= linieNoua || c!= coloanaNoua)
            {
                if (tabla[l, c] != null)
                    return false;
                l += dl;
                c += dc;
            }
            return true;
            
        }
    }
}
