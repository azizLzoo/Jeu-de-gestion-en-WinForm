using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt;

namespace ProjetStargate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string sqlNbMission = "SELECT COUNT(*) FROM Mission";
            int nbMission;
            string sql = "SELECT nomPlanete || '-' || numero AS nom, ";
           /* try
            {
                SQLiteCommand cmdNb = new SQLiteCommand(sqlNbMission, Connexion.Connec);
                nbMission = Convert.ToInt32(cmdNb.ExecuteScalar());
                for(int i=0; i<nbMission; i++)
                {

                }

            }*/
        }

        private void btnMission_Click(object sender, EventArgs e)
        {
            Form3 authentification = new Form3();
            authentification.ShowDialog();
            if (authentification.DialogResult == DialogResult.OK)
            {
                NouvelleMission mission = new NouvelleMission();
                mission.ShowDialog();
            }
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {

            userControl11.Visible = false;
            grpBox67.Visible = true;


        }

        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void grpBox67_Enter(object sender, EventArgs e)
        {

        }

        private void btnRace_Click(object sender, EventArgs e)
        {
            userControl11.Visible = false;
            grpBox67.Visible = false;
        }

        private void btnTableau_Click(object sender, EventArgs e)
        {
            userControl11.Visible = true;
            grpBox67.Visible = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
