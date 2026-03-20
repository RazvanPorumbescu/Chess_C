using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace joc_sah
{
        public enum Culoare
        {
            Alb,
            Negru
        }
    public abstract class Piesa
    {
        private Culoare culoare; 
        private int linie; 
        private int coloana;

        public Culoare getCuloare()
        {
            return culoare;
        }
        public int getLinie()
        { 
            return linie;
        }
        public int getColoana()
        {
            return coloana;
        }
        public void SetLinie(int linieNoua)
        {
            linie = linieNoua;
        }
        public void SetColoana(int coloanaNoua)
        {
            coloana = coloanaNoua;
        }
        public Piesa(Culoare culoare, int linie, int coloana)
        {
            this.culoare = culoare;
            this.linie = linie;
            this.coloana = coloana;
        }
        public abstract bool EsteMutareValida(int linieNoua, int coloanaNoua, Piesa[,]tabla);
        protected bool EsteinLimite(int linieNoua,int coloanaNoua)
        {
            if (linieNoua < 0)
                return false;
            if (linieNoua >7)
                return false;
            if (coloanaNoua < 0)
                return false;
            if (coloanaNoua > 7)
                return false;
            return true;
        }
    }
    
}
