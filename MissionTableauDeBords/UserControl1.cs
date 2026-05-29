using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MissionTableauDeBords
{
    public partial class UserControl1: UserControl
    {
        private string _nom;
        private string _dateDebut;
        private string _dateFin;
        private string _chef;
        private string _budget;

        public string nom { get { return _nom; } set { _nom = value; if (lblNom != null) lblNom.Text = value; } }
        public string dateDebut { get { return _dateDebut; } set { _dateDebut = value; if (lblDateDebut != null) lblDateDebut.Text = value; } }
        public string dateFin { get { return _dateFin; } set { _dateFin = value; if (lblDateFin != null) lblDateFin.Text = value; } }
        public string chef { get { return _chef; } set { _chef = value; if (lblChef != null) lblChef.Text = value; } }
        public string budget { get { return _budget; } set { _budget = value; if (lblBudget != null) lblBudget.Text = value; } }
        public string statut { get { return lblStatut.Text; } set { lblStatut.Text = value; } }
        public UserControl1() 
        {
            InitializeComponent();

        }
        public UserControl1(string logo, string titre, string debut, string fin, string chef, string budget, string statut)
        {
            InitializeComponent();
            lblNom.Text = titre;
            lblDateDebut.Text = "Début : " + debut;
            lblDateFin.Text = "Fin : " + fin;
            lblChef.Text = "Commandant : " + chef;
            lblBudget.Text ="Budget : " + budget + "€";
            lblStatut.Text = statut;
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.SetStyle(ControlStyles.Opaque, false);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(15, 23, 34);
        }
    }
}
