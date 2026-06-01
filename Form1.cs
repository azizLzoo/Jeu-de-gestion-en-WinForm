using BCrypt;
using MissionTableauDeBords;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetStargate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void ChargerMissions()
        {

            flowMissions.Controls.Clear();
            

            string sql = @"SELECT m.nomPlanete, m.numero, m.dateDepart, m.dateRetour, m.matriculeChef, m.budget, 
                           mem.nom || ' ' || mem.prenom AS chef,
                           CASE 
                            WHEN m.dateDepart > date('now') THEN 'À venir'
                            WHEN m.dateRetour < date('now') THEN 'Terminée' 
                            ELSE 'En cours' END AS statut
                        FROM Mission m
                        JOIN Membre mem ON m.matriculeChef = mem.matricule
                        ORDER BY 4 DESC";
            SQLiteCommand cmd = new SQLiteCommand(sql, Connexion.Connec);
            SQLiteDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                UserControl1 uc = new UserControl1(
                    "",
                    reader["nomPlanete"].ToString() + " - Mission " + reader["numero"].ToString(),
                    reader["dateDepart"].ToString(),
                    reader["dateRetour"].ToString(),
                    reader["chef"].ToString(),
                    reader["budget"].ToString(),
                    reader["statut"].ToString()
                );
                uc.planete = reader["nomPlanete"].ToString();
                uc.numero = reader["numero"].ToString();
                if(uc.statut == "Terminée")
                {
                    uc.lblStatut.ForeColor = Color.FromArgb(255, 0, 0);
                }
                else if(uc.statut == "En cours") {
                    uc.lblStatut.ForeColor = Color.FromArgb(0, 255, 0);
                 }
                else
                {
                    uc.lblStatut.ForeColor = Color.FromArgb(255, 255, 0);
                }

                uc.Margin = new Padding(0, 15, 0, 15);
                flowMissions.Controls.Add(uc);
            }
            this.Controls.Add(flowMissions);

        }

        private void ChargerDonneesDeconnectees()
        {
            ProjetStargate.MesDatas.DsGlobal.Clear();

            string sqlMission = "SELECT * FROM Mission";
            string sqlComposer = "SELECT * FROM composer";
            string sqlMembre = "SELECT * FROM membre";
            string sqlMilitaire = "SELECT * FROM Militaire";
            string sqlCivil = "SELECT * FROM Civil";
            string sqlObjectif = "SELECT * FROM ObjectifCapture";

            try
            {
                SQLiteDataAdapter daMission = new SQLiteDataAdapter(sqlMission, Connexion.Connec);
                daMission.Fill(ProjetStargate.MesDatas.DsGlobal, "Mission");

                SQLiteDataAdapter daComposer = new SQLiteDataAdapter(sqlComposer, Connexion.Connec);
                daComposer.Fill(ProjetStargate.MesDatas.DsGlobal, "Composer");

                SQLiteDataAdapter daMembre = new SQLiteDataAdapter(sqlMembre, Connexion.Connec);
                daMembre.Fill(ProjetStargate.MesDatas.DsGlobal, "Membre");

                SQLiteDataAdapter daMilitaire = new SQLiteDataAdapter(sqlMilitaire, Connexion.Connec);
                daMilitaire.Fill(ProjetStargate.MesDatas.DsGlobal, "Militaire");

                SQLiteDataAdapter daCivil = new SQLiteDataAdapter(sqlCivil, Connexion.Connec);
                daCivil.Fill(ProjetStargate.MesDatas.DsGlobal, "Civil");

                SQLiteDataAdapter daObjectif = new SQLiteDataAdapter(sqlObjectif, Connexion.Connec);
                daObjectif.Fill(ProjetStargate.MesDatas.DsGlobal, "ObjectifCapture");
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Erreur lors du chargement des données en mode déconnecté : " + ex.Message);
            }
        }

        public void OuvrirVisionMission(string cheminImage, string nom, string budget, string dateDebut, string dateFin, string chef, string planete, string numero)
        {
           

            // 2. On instancie la fenêtre de détails en lui fournissant ses données textuelles
            visionMission fenetre = new visionMission(cheminImage, nom, budget, dateDebut, dateFin, chef, planete, numero);

            // 3. On l'affiche fièrement à l'écran !
            fenetre.ShowDialog();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
            btnTableau.Height = 65;
            btnInfo.Height = 45;
            btnRace.Height = 45;
            btnMission.Height = 45;
            flowMissions.Padding = new Padding(10, 20, 10, 20);
            flowMissions.BackColor = Color.FromArgb(10, 15, 24);
            ChargerDonneesDeconnectees();

            pnlPlanete.Visible = false;
            string sqlNbMission = "SELECT COUNT(*) FROM Mission";
            int nbMission;
            string sql = "SELECT nomPlanete || '-' || numero AS nom, ";
            ChargerMissions();
        }

        

        private void btnMission_Click(object sender, EventArgs e)
        {
            btnTableau.Height = 45;
            btnInfo.Height = 45;
            btnRace.Height = 45;
            btnMission.Height = 65;


            Form3 authentification = new Form3();
            authentification.ShowDialog();
            if (authentification.DialogResult == DialogResult.OK)
            {
                NouvelleMission mission = new NouvelleMission();
                mission.ShowDialog();
                if (mission.DialogResult == DialogResult.OK)
                {
                    parametreNouvelleMission parametre = new parametreNouvelleMission(mission.nomMission, mission.chef, mission);
                    parametre.ShowDialog();
                    if(parametre.DialogResult == DialogResult.OK)
                    {
                        Form1_Load(sender, e);
                    }
                }
            }
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            
            btnTableau.Height = 45;
            btnInfo.Height = 65;
            btnRace.Height = 45;
            btnMission.Height = 45;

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
            int y = 20;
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
            btnTableau.Height = 45;
            btnInfo.Height = 45;
            btnRace.Height = 65;
            btnMission.Height = 45;

            pnlPlanete.Visible = false;
        }

        private void btnTableau_Click(object sender, EventArgs e)
        {
            btnTableau.Height = 65;
            btnInfo.Height = 45;
            btnRace.Height = 45;
            btnMission.Height = 45;
            

            pnlPlanete.Visible = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void ucPlanete1_Load(object sender, EventArgs e)
        {

        }

        private void flowMissions_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
