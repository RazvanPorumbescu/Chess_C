using System;
using System.Drawing;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Drawing.Text;

namespace joc_sah
{
    public partial class MainForm : Form
    {
        private TablaDeJoc joculMeu;
        private Button[,] butoaneGrafice = new Button[8, 8];
        private bool piesaSelectata = false;
        private int sursaL, sursaC;
        private bool jocTerminat = false;
        private Panel panelFinal;
        private Label labelMesaj;
        private TcpListener server;
        private TcpClient client;
        private NetworkStream fluxDate;
        private bool suntServer;
        private string ipServer;

        private Label Status;

        public MainForm(bool esteServer, string ip = "")
        {
            this.Size = new Size(850, 650);
            joculMeu = new TablaDeJoc();

            this.suntServer = esteServer;
            this.ipServer = ip;

            InitializeControale();
            ConfigurareMeniuFinal();
            ConfigurareUI();
            GenereazaTablaPeEcran();
            ActualizeazaStatus();
            Thread firConectare = new Thread(() =>
            {
                try
                {
                    if (suntServer)
                    {
                        server = new TcpListener(IPAddress.Any, 8888);
                        server.Start();
                        
                        client = server.AcceptTcpClient();
                    }
                    else
                    {
                        client = new TcpClient();
                        client.Connect(ipServer, 8888);

                    }
                    this.fluxDate = client.GetStream();
                    this.Invoke((MethodInvoker)delegate
                    {
                        Status.Text = "Conectat! Jocul începe.";
                    });
                    AsteaptaMutareInamic();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la conexiunea desktop: " + ex.Message);
                }
            });
            firConectare.IsBackground = true;
            firConectare.Start();
        }

        private void GenereazaTablaPeEcran()
        {
            int dim = 65; 
            int offsetStanga = 250; 

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(dim, dim);
                    btn.Location = new Point(offsetStanga + (j * dim), 50 + (i * dim));

                    if ((i + j) % 2 == 0) btn.BackColor = Color.Bisque;
                    else btn.BackColor = Color.SaddleBrown;

                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;

                    butoaneGrafice[i, j] = btn;
                    btn.Click += new EventHandler(PatratelClick);
                    this.Controls.Add(btn);
                }
            }
            ActualizeazaInterfata();
        }
        private void PatratelClick(object sender, EventArgs e)
        {
            if (this.fluxDate == null)
            {
                MessageBox.Show("Așteptați până când se conectează partenerul!");
                return; 
            }

            if (jocTerminat)
                return;

            Button butonApasat = (Button)sender;
            int clickL = -1, clickC = -1;
            for (int i = 0; i < 8; i++) 
            {
                for (int j = 0; j < 8; j++)
                    if (butoaneGrafice[i, j] == butonApasat)
                    {
                        clickL = i;
                        clickC = j;

                    }
            }
            if (piesaSelectata == false)
            {
                Piesa p = joculMeu.GetTabla()[clickL, clickC];
                if (p != null && p.getCuloare() == joculMeu.GetJucatorCurent())
                {
                    if ((suntServer && p.getCuloare() == Culoare.Negru) ||
                (!suntServer && p.getCuloare() == Culoare.Alb))
                    {
                        MessageBox.Show("Nu este rândul tău! Așteaptă mutarea adversarului.");
                        return;
                    }
                    sursaL = clickL;
                    sursaC = clickC;
                    piesaSelectata = true;
                    butonApasat.BackColor = Color.Yellow;
                }
            }
            else
            {
                bool mutareReusita = joculMeu.MutaPiesa(sursaL, sursaC, clickL, clickC);

                if (mutareReusita)
                {
                    ActualizeazaInterfata();
                    Culoare jucatorCareUrmeaza = joculMeu.GetJucatorCurent();
                    if (joculMeu.EsteinSah(jucatorCareUrmeaza))
                    {

                        if (joculMeu.EsteSahMat(jucatorCareUrmeaza))
                        {
                            string castigator;

                            if (jucatorCareUrmeaza == Culoare.Alb)
                            {
                                
                                castigator = "Negru";
                            }
                            else
                            {
                               
                                castigator = "Alb";
                            }

                            MessageBox.Show("SAH MAT! Jucătorul " + castigator + " a castigat.");
                            jocTerminat = true;
                            Status.Text = "JOC TERMINAT! Castigator: " + castigator;

                            panelFinal.Visible = true;
                            panelFinal.BringToFront();

                        }
                        else
                        {
                            MessageBox.Show("Atenție! Regele " + jucatorCareUrmeaza + " este în ȘAH!");
                        }
                    }
                    ActualizeazaStatus();
                    TrimiteMutare(sursaL, sursaC, clickL, clickC);
                }
                else
                {
                    MessageBox.Show("Mutare ilegală!");
                }

                
                ReseteazaCuloriTabla();
                piesaSelectata = false;

            }


        }
        private void ReseteazaCuloriTabla()
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if ((i + j) % 2 == 0) butoaneGrafice[i, j].BackColor = Color.Bisque;
                    else butoaneGrafice[i, j].BackColor = Color.SaddleBrown;
                }
            }
        }

        private void ActualizeazaInterfata()
        {
            Piesa[,] matrice = joculMeu.GetTabla();

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Piesa p = matrice[i, j];
                    if (p != null)
                    {
                        string numePiesa = p.GetType().Name.ToLower();
                        string culoare;
                        if (p.getCuloare() == Culoare.Alb)
                        {
                            culoare = "alb";
                        }
                        else
                        {
                            culoare = "negru";
                        }

                        string cheieResursa = numePiesa + " " + culoare;

                        object resursa = Properties.Resources.ResourceManager.GetObject(cheieResursa);

                        if (resursa != null)
                        {
                            butoaneGrafice[i, j].BackgroundImage = (Image)resursa;
                            butoaneGrafice[i, j].BackgroundImageLayout = ImageLayout.Stretch;
                        }
                    }
                    else
                    {
                        butoaneGrafice[i, j].BackgroundImage = null;
                    }
                }
            }
        }
        private void InitializeControale()
        {
           
            this.Status = new Label() { AutoSize = true };
            this.Controls.Add(Status);

        }
        private void ConfigurareMeniuFinal()
        {
            panelFinal = new Panel();
            panelFinal.Size = new Size(350, 180);
            panelFinal.Location = new Point(400, 200); 
            panelFinal.BackColor = Color.LightGray;
            panelFinal.BorderStyle = BorderStyle.FixedSingle;
            panelFinal.Visible = false;

            labelMesaj = new Label();
            labelMesaj.Text = "Jocul s-a terminat!\nPentru a reveni la meniul principal,\napasati butonul de mai jos:";
            labelMesaj.TextAlign = ContentAlignment.MiddleCenter;
            labelMesaj.Dock = DockStyle.Top;
            labelMesaj.Height = 80;
            labelMesaj.Font = new Font("Arial", 10, FontStyle.Bold);

            Button butonMeniu = new Button();
            butonMeniu.Text = "MENIU PRINCIPAL";
            butonMeniu.Size = new Size(160, 45);
            butonMeniu.Location = new Point((panelFinal.Width - butonMeniu.Width) / 2, 100);
            butonMeniu.BackColor = Color.LightBlue;

            butonMeniu.Click += (object sender, EventArgs e) =>
            {
                this.Close();

                foreach (Form f in Application.OpenForms)
                {
                    if (f is StartForm)
                    {
                        f.Show(); 
                        return;
                    }
                }  
            };

            panelFinal.Controls.Add(labelMesaj);
            panelFinal.Controls.Add(butonMeniu);
            this.Controls.Add(panelFinal);

            panelFinal.BringToFront();
        }
        private void ConfigurareUI()
        {
            this.Text = "Șah";
            Status.Location = new Point(10, 100);
        }

        private void ActualizeazaStatus()
        {
            string culoareCurenta = joculMeu.GetJucatorCurent().ToString();
            Status.Text = "Rândul curent: " + culoareCurenta + "\n";
        }


        public void PornesteServer()
        {
            server = new TcpListener(IPAddress.Any, 8888);
            server.Start();
            client = server.AcceptTcpClient();
            fluxDate = client.GetStream();
        }
        public void ConecteazaLaServer(string ipServer)
        {
            client = new TcpClient();
            client.Connect(ipServer, 8888);
            fluxDate = client.GetStream();
        }
        public void TrimiteMutare(int sursaL, int sursaC, int clickL, int clickC)
        {
        
            if (this.fluxDate == null)
            {
                return;
            }

            try
            {
                string mesaj = sursaL + "," + sursaC + "," + clickL + "," + clickC;
                byte[] date = System.Text.Encoding.ASCII.GetBytes(mesaj);

                if (fluxDate.CanWrite)
                {
                    fluxDate.Write(date, 0, date.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare trimitere: " + ex.Message);
            }
        }
        private void AsteaptaMutareInamic()
        {
            Thread firAsteptare = new Thread(() =>
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int bytesCititi = fluxDate.Read(buffer, 0, buffer.Length);

                    if (bytesCititi > 0)
                    {
                        string mesajPrimit = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesCititi);
                        ProceseazaMutarePrimita(mesajPrimit);
                    }
                }

            });
            firAsteptare.IsBackground = true;
            firAsteptare.Start();
        }

        private void ProceseazaMutarePrimita(string mesaj)
        {
            string[] parti = mesaj.Split(',');
            int lSursa = int.Parse(parti[0]);
            int cSursa = int.Parse(parti[1]);
            int lDest = int.Parse(parti[2]);
            int cDest = int.Parse(parti[3]);

            this.Invoke((MethodInvoker)delegate
            {
                joculMeu.MutaPiesa(lSursa, cSursa, lDest, cDest);
                ActualizeazaInterfata();
                ActualizeazaStatus();
                ReseteazaCuloriTabla();
                Culoare jucatorCurent = joculMeu.GetJucatorCurent();
                if (joculMeu.EsteSahMat(jucatorCurent))
                {
                    string castigator = (jucatorCurent == Culoare.Alb) ? "Negru" : "Alb";

                   
                    MessageBox.Show("SAH MAT! Jucătorul " + castigator + " a castigat.");

                    jocTerminat = true;
                    Status.Text = "JOC TERMINAT! Castigator: " + castigator;

                    
                    panelFinal.Visible = true;
                    panelFinal.BringToFront();
                }
            });
        }
    }
}

