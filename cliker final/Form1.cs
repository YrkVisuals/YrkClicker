using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cliker_final
{
    public partial class Form1 : Form
    {
        int compteur = 0;
        int nbsec = 0;
        int cookieParClick = 1;
        public Form1()
        {
            InitializeComponent();
        }
        private void cliker_Click(object sender, EventArgs e)
        {
            compteur += cookieParClick;
            Cookie.Text = compteur.ToString();
            if (compteur >= 1000000000000)
            {
                panelTroll.Visible = true;
            }
        }

        private void Cookie_Click(object sender, EventArgs e)
        {
            
        }

        //ajout cookie/clic

        private void plus5_Click(object sender, EventArgs e)
        {
            if (compteur >= 100)
            {
                cookieParClick = 5;
                compteur -= 100;
                Cookie.Text = compteur.ToString();
            }
        }

        private void plus10_Click(object sender, EventArgs e)
        {
            if (compteur >= 1000)
            {
                cookieParClick = 10;
                compteur -= 1000;
                Cookie.Text = compteur.ToString();
            }
        }

        private void plus100_Click(object sender, EventArgs e)
        {
            if (compteur >= 10000)
            {
                cookieParClick = 100;
                compteur -= 10000;
                Cookie.Text = compteur.ToString();
            }
        }

        private void plus1000_Click(object sender, EventArgs e)
        {
            if (compteur >= 1000000)
            {
                cookieParClick = 1000;
                compteur -= 1000000;
                Cookie.Text = compteur.ToString();
            }
        }

        //cookies par seconde

        private void plus5sec_Click(object sender, EventArgs e)
        {
            if (compteur >= 20)
            {
                timer1.Enabled = true;
                nbsec += 5;
                cookieSec.Visible = true;
                cookieSec.Text = "+ " + nbsec + "/sec";
                compteur -= 20;
                Cookie.Text = compteur.ToString();
            }
        }

        private void plus10sec_Click(object sender, EventArgs e)
        {
            if (compteur >= 300)
            {
                timer1.Enabled = true;
                nbsec += 10;
                cookieSec.Visible = true;
                cookieSec.Text = "+ " + nbsec + "/sec";
                compteur -= 300;
                Cookie.Text = compteur.ToString();
            }
        }

        private void plus100sec_Click(object sender, EventArgs e)
        {
            if (compteur >= 4000)
            {
                timer1.Enabled = true;
                nbsec += 100;
                cookieSec.Visible = true;
                cookieSec.Text = "+ " + nbsec + "/sec";
                compteur -= 4000;
                Cookie.Text = compteur.ToString();
            }
        }

        private void plus1000sec_Click(object sender, EventArgs e)
        {
            if (compteur >= 100000)
            {
                timer1.Enabled = true;
                nbsec += 1000;
                cookieSec.Visible = true;
                cookieSec.Text = "+ " + nbsec + "/sec";
                compteur -= 100000;
                Cookie.Text = compteur.ToString();
            }
        }

        //timer

        private void timer1_Tick(object sender, EventArgs e)
        {
            compteur += nbsec;
            Cookie.Text = compteur.ToString();
            cookieSec.Text = "+ " + nbsec + "/sec";
            if (compteur >= 1000000000000)
            {
                panelTroll.Visible = true;
            }
        }

        private void cookieSec_Click(object sender, EventArgs e)
        {
            cookieSec.Text = "+ " + nbsec + "/sec";
        }

        private void cheatPlus100_Click(object sender, EventArgs e)
        {
            compteur += 100;
            Cookie.Text = compteur.ToString();
        }

        private void panelTroll_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
