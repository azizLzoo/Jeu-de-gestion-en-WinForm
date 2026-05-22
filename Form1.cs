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
            cboAllie.Visible = false;
            cboEnnemi.Visible = false;

            btnTableau.Height = 45;
            btnInfo.Height = 45;
            btnRace.Height = 45;
            btnMission.Height = 65;

            btnInfo.Font = new Font(btnInfo.Font, FontStyle.Regular);
            btnTableau.Font = new Font(btnTableau.Font, FontStyle.Regular);
            btnMission.Font = new Font(btnMission.Font, FontStyle.Bold);
            btnRace.Font = new Font(btnRace.Font, FontStyle.Regular);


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
            cboAllie.Visible = false;
            cboEnnemi.Visible = false;

            btnTableau.Height = 45;
            btnInfo.Height = 65;
            btnRace.Height = 45;
            btnMission.Height = 45;

            btnInfo.Font = new Font(btnInfo.Font, FontStyle.Bold);
            btnTableau.Font = new Font(btnTableau.Font, FontStyle.Regular);
            btnMission.Font = new Font(btnMission.Font, FontStyle.Regular);
            btnRace.Font = new Font(btnRace.Font, FontStyle.Regular);

            userControl11.Visible = false;
            pnlPlanete.Visible = true;
            pnlPlanete.Controls.Clear();

            // Charger les planètes depuis la base de données
            string sql = "SELECT nom, temperature, gravite, databazON FROM Planete";
            SQLiteDataAdapter da = new SQLiteDataAdapter(sql, Connexion.Connec);

            if (MesDatas.DsGlobal.Tables.Contains("Planete"))
                MesDatas.DsGlobal.Tables["Planete"].Clear();

            da.Fill(MesDatas.DsGlobal, "Planete");
            Connexion.FermerConnexion();

            // Créer un UC par planète et l'ajouter dans le groupbox
            int x = 10;
            int y = 50;
            foreach (DataRow row in MesDatas.DsGlobal.Tables["Planete"].Rows)
            {
                string nom = row["nom"].ToString();

                double temperature = row["temperature"] != DBNull.Value ?
                    Convert.ToDouble(row["temperature"]) : 0;

                double gravite = row["gravite"] != DBNull.Value ?
                    Convert.ToDouble(row["gravite"]) : 0;

                int databaz = row["databazON"] != DBNull.Value ?
                    Convert.ToInt32(row["databazON"]) : 0;

                UcPlanete uc = new UcPlanete(nom, temperature, gravite, databaz);
                uc.Location = new System.Drawing.Point(x, y);
                pnlPlanete.Controls.Add(uc);

                x += 10000;
                if (x > pnlPlanete.Width - 130)
                {
                    x = 10;
                    y += 130;
                }
            }
        }


            

        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void grpBox67_Enter(object sender, EventArgs e)
        {

        }

        private void btnRace_Click(object sender, EventArgs e)
        {
            cboAllie.Visible = true;
            cboEnnemi.Visible = true;

            btnTableau.Height = 45;
            btnInfo.Height = 45;
            btnRace.Height = 65;
            btnMission.Height = 45;

            btnInfo.Font = new Font(btnInfo.Font, FontStyle.Regular);
            btnTableau.Font = new Font(btnTableau.Font, FontStyle.Regular);
            btnMission.Font = new Font(btnMission.Font, FontStyle.Regular);
            btnRace.Font = new Font(btnRace.Font, FontStyle.Bold);

            userControl11.Visible = false;
            pnlPlanete.Visible = false;
        }

        private void btnTableau_Click(object sender, EventArgs e)
        {
            cboAllie.Visible = false;
            cboEnnemi.Visible = false;

            btnTableau.Height = 65;
            btnInfo.Height = 45;
            btnRace.Height = 45;
            btnMission.Height = 45;

            btnInfo.Font = new Font(btnInfo.Font, FontStyle.Regular);
            btnTableau.Font = new Font(btnTableau.Font, FontStyle.Bold);
            btnMission.Font = new Font(btnMission.Font, FontStyle.Regular);
            btnRace.Font = new Font(btnRace.Font, FontStyle.Regular);


            userControl11.Visible = true;
            pnlPlanete.Visible = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
