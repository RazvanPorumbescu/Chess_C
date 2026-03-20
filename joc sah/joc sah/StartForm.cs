using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace joc_sah
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm joc = new MainForm(true, "");
            joc.Show();
            this.Hide();
        }

        private void btnIesire_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHost_Click(object sender, EventArgs e)
        {
            MainForm joc = new MainForm(true);
            joc.Show();
            this.Hide();
        }

        private void btnJoin_Click(object sender, EventArgs e)
        {
            string ipAdresa = Microsoft.VisualBasic.Interaction.InputBox("Introdu IP-ul partenerului:", "Conectare Rețea", "127.0.0.1");
            if (!string.IsNullOrEmpty(ipAdresa))
            {
                MainForm joc = new MainForm(false, ipAdresa);
                joc.Show();
                this.Hide();
            }
        }

        private void StartForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
