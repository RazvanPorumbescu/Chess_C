using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace joc_sah
{
    public class TablaDeJoc
    {
        private Piesa[,] tabla;
        private Culoare jucatorCurent;

        public Piesa[,] GetTabla()
        {
            return tabla;
        }
        public Culoare GetJucatorCurent()
        {
            return jucatorCurent;
        }
        public TablaDeJoc()
        {
            this.tabla = new Piesa[8, 8];
            this.jucatorCurent = Culoare.Alb;
            InitializeazaTabla();
        }
        private void InitializeazaTabla()
        {

            for(int col=0;col<8;col++)
            {
                tabla[1, col] = new Pion(Culoare.Alb, 1, col);
                tabla[6, col] = new Pion(Culoare.Negru, 6, col);
            }

            tabla[0, 0] = new Tura(Culoare.Alb, 0, 0);
            tabla[0, 7]  = new Tura(Culoare.Alb, 0, 7);
            tabla[7, 0] = new Tura(Culoare.Negru, 7, 0);
            tabla[7, 7] = new Tura(Culoare.Negru, 7, 7);

            tabla[0, 1] = new Cal(Culoare.Alb, 0, 1);
            tabla[0, 6] = new Cal(Culoare.Alb, 0, 6);
            tabla[7, 1] = new Cal(Culoare.Negru, 7, 1);
            tabla[7, 6] = new Cal(Culoare.Negru, 7, 6);

            tabla[0, 2] = new Nebun(Culoare.Alb, 0, 2);
            tabla[0, 5] = new Nebun(Culoare.Alb, 0, 5);
            tabla[7, 2] = new Nebun(Culoare.Negru, 7, 2);
            tabla[7, 5] = new Nebun(Culoare.Negru, 7, 5);

            tabla[0, 3] = new Regina(Culoare.Alb, 0, 3);
            tabla[7, 3] = new Regina(Culoare.Negru, 7, 3);

            tabla[0, 4] = new Rege(Culoare.Alb, 0, 4);
            tabla[7, 4] = new Rege(Culoare.Negru, 7, 4);
        }
        public bool MutaPiesa(int lSursa, int cSursa, int lDest, int cDest)
        {
            Piesa piesaDeMutat = tabla[lSursa, cSursa];
            if (piesaDeMutat == null || piesaDeMutat.getCuloare() != jucatorCurent)
            {
                return false;
            }
            if (piesaDeMutat.EsteMutareValida(lDest, cDest, tabla) == false)
            {
                return false;
            }

            Piesa piesaStearsa = tabla[lDest, cDest];

            tabla[lDest, cDest] = piesaDeMutat;
            tabla[lSursa, cSursa] = null;

            int vecheL = piesaDeMutat.getLinie();
            int vecheC = piesaDeMutat.getColoana();

            piesaDeMutat.SetLinie(lDest);
            piesaDeMutat.SetColoana(cDest);

            if(EsteinSah(jucatorCurent))
            {
                tabla[lSursa, cSursa] = piesaDeMutat;
                tabla[lDest, cDest] = piesaStearsa;
                piesaDeMutat.SetLinie(vecheL);
                piesaDeMutat.SetColoana(vecheC);
                return false;
            }
           
            if (jucatorCurent == Culoare.Alb)
            {
                jucatorCurent = Culoare.Negru;
            }
            else
            {
                jucatorCurent = Culoare.Alb;
            }
            return true;
        }
        public bool EsteinSah(Culoare culoareRege)
        {
            int regeL = -1;
            int regeC = -1;
            for(int i=0;i<8;i++)
            {
                for(int j=0;j<8;j++)
                {
                    if (tabla[i,j] is Rege && tabla[i,j].getCuloare()==culoareRege)
                    {
                        regeL = i;
                        regeC = j;
                    }
                }
            }
            for(int i=0;i<8;i++)
            {
                for(int j=0;j<8;j++)
                {
                    Piesa p = tabla[i, j];
                    if(p!=null && p.getCuloare()!=culoareRege)
                    {
                        if(p.EsteMutareValida(regeL,regeC,tabla))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        
        private bool TesteazaMutare(int lSursa,int cSursa, int lDest,int cDest,Culoare culoare)
        {
            Piesa piesaDeMutat = tabla[lSursa, cSursa];
            Piesa piesaStearsa = tabla[lDest, cDest];

            tabla[lDest, cDest] = piesaDeMutat;
            tabla[lSursa, cSursa] = null;

            int vecheL = piesaDeMutat.getLinie();
            int vecheC = piesaDeMutat.getColoana();

            piesaDeMutat.SetLinie(lDest);
            piesaDeMutat.SetColoana(cDest);

            bool inSah = EsteinSah(culoare);
            tabla[lSursa, cSursa] = piesaDeMutat;
            tabla[lDest, cDest] = piesaStearsa;

            piesaDeMutat.SetLinie(vecheL);
            piesaDeMutat.SetColoana(vecheC);

            if (inSah == false)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool EsteSahMat(Culoare culoare)
        {
            if (EsteinSah(culoare) == false)
                return false;
           
            for(int i=0;i<8;i++)
            {
                for(int j=0;j<8;j++)
                {
                    Piesa p = tabla[i, j];
                    if(p!=null && p.getCuloare()==culoare)
                    {
                        for(int lDest=0;lDest<8;lDest++)
                        {
                            for(int cDest=0;cDest<8;cDest++)
                            {
                                if(p.EsteMutareValida(lDest,cDest,tabla))
                                {
                                    if (TesteazaMutare(i, j, lDest, cDest, culoare))
                                    {
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }

            }
            return true;
        }
    
    }
}
  