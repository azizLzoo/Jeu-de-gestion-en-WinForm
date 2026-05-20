using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetStargate
{
    public partial class UcPlanete : UserControl
    {
        // Constructeur vide obligatoire pour le designer
        public UcPlanete()
        {
            InitializeComponent();
        }

        // Constructeur avec paramètres
        public UcPlanete(string nom, double temperature, double gravite, int databaz)
        {
            InitializeComponent();

            lblNom.Text = nom;
            lblTemp.Text = "🌡️ " + temperature + "°";
            lblGravite.Text = "Gravité : " + gravite;

            if (databaz == 1)
            {
                lblDatabaz.Text = "Présence de Databaz";
                lblDatabaz.ForeColor = Color.Green;
            }
            else
            {
                lblDatabaz.Text = "Pas de Databaz";
                lblDatabaz.ForeColor = Color.Red;
            }

            try
            {
                picPlanete.Image = Image.FromFile(@"images\" + nom + ".png");
            }
            catch { }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(180, 15, 23, 34);

        }
    }
}
