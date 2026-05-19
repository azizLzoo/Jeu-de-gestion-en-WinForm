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
        public UserControl1() 
        {
            InitializeComponent();

        }
        public UserControl1(string logo, string titre, string debut, string fin, string chef, string budget)
        {
            InitializeComponent();
            lblNom.Text = titre;
            lblDateDebut.Text = debut;
            lblDateFin.Text = fin;
            lblChef.Text = chef;
            lblBudget.Text = budget;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(180, 15, 23, 34);
        }
    }
}
