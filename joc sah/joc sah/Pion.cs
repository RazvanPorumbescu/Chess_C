using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace joc_sah
{
    public class Pion: Piesa
    {
        public Pion(Culoare culoare,int linie,int coloana)
            :base(culoare,linie,coloana)
        {

        }
        public override bool EsteMutareValida(int linieNoua, int coloanaNoua, Piesa[,] tabla)
        {
            if (EsteinLimite(linieNoua, coloanaNoua) == false) 
                return false;
            int directie;
            if(this.getCuloare()==Culoare.Alb)
            {
                directie = 1;
            }
            else
            {
                directie = -1;
            }
            int deltaLinie = linieNoua - this.getLinie();
            int deltaColoana = Math.Abs(coloanaNoua - this.getColoana());
            if(deltaColoana==0 && deltaLinie==directie)
            {
                Piesa piesaDestinatie = tabla[linieNoua, coloanaNoua];
                if (piesaDestinatie == null)
                    return true;
                else
                    return false;
            }

            if(deltaColoana==1 && deltaLinie==directie)
            {
                Piesa piesaDestinatie = tabla[linieNoua, coloanaNoua];
                if (piesaDestinatie == null)
                    return false;
                if (piesaDestinatie.getCuloare() == this.getCuloare())
                    return false;
                return true;
            }
            
            if(deltaColoana==0 && deltaLinie==2*directie)
            {
                bool esteLaStart = false;
                if((this.getCuloare()==Culoare.Alb && this.getLinie()==1)||(this.getCuloare()==Culoare.Negru && this.getLinie()==6))
                    esteLaStart=true;

                if (esteLaStart == true)
                {
                    int linieIntermediara = this.getLinie() + directie;
                    if (tabla[linieNoua, coloanaNoua] == null && tabla[linieIntermediara, this.getColoana()] == null)
                        return true;
                
                }
            }
            return false;
        }
    }
}
