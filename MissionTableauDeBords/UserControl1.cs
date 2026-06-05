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
    public partial class UserControl1: UserControl
    {
       
        private string _planete;
        private string _numero;
        private string _nom;
        private string _dateDebut;
        private string _dateFin;
        private string _chef;
        private string _budget;

        public Image image { get { return pic.Image; } } 
        public string planete { get { return _planete; } set { _planete = value; } }
        public string numero { get { return _numero; } set { _numero = value; } }

        public string nom { get { return _nom; } set { _nom = value; } }
        public string dateDebut { get { return _dateDebut; } set { _dateDebut = value; } }
        public string dateFin { get { return _dateFin; } set { _dateFin = value; } }
        public string chef { get { return _chef; } set { _chef = value; } }
        public string budget { get { return _budget; } set { _budget = value; } }
        public string statut { get { return lblStatut.Text; } set { lblStatut.Text = value; } }
        public UserControl1() 
        {
            InitializeComponent();

        }
        public UserControl1(string titre, string debut, string fin, string chef, string budget, string statut)
        {
            InitializeComponent();
            _nom = titre;
            _dateDebut = debut;
            _dateFin = fin;
            _chef = chef;
            _budget = budget;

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
            visionMission mission = new visionMission(pic.Image, _nom, _budget, _dateDebut, _dateFin, _chef, _planete, _numero);
            mission.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
                this.BackColor = Color.FromArgb(15, 23, 34);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void picLoupe_MouseHover(object sender, EventArgs e)
        {
        }


        private void picLoupe_MouseEnter(object sender, EventArgs e)
        {
            picLoupe.BackColor = Color.FromArgb(51, 153, 255);

        }

        private void picLoupe_MouseLeave_1(object sender, EventArgs e)
        {
            picLoupe.BackColor = Color.Transparent;

        }
    }
}
