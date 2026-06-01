using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetStargate
{
    public partial class visionMission : Form
    {
        // On n'a plus besoin de stocker le UserControl ici !

        public visionMission()
        {
            InitializeComponent();
        }
        private string numeroMission;
        private string planeteMission;

        // Le constructeur reçoit maintenant directement les textes bruts
        public visionMission(string image, string nom, string budget, string dateDebut, string dateFin, string chef, string numero, string planete)
        {
            InitializeComponent();
            //picMission.Image = Image.FromFile(image);
            lblNomMission.Text = nom;
            lblBudget.Text += budget;
            lblDateDepart.Text += dateDebut;
            lblDateRetour.Text += dateFin;
            lblChef.Text += chef;
            numeroMission = numero;
            planeteMission = planete;
        }
        private void ChargerDonneesDeconnectees(string planeteMission, int numeroMission)
        {
            // 1. On nettoie le DataSet avant de recharger la mission spécifique
            MesDatas.DsGlobal.Clear();

            string sqlMission = "SELECT * FROM Mission WHERE nomPlanete = @planete AND numero = @numero";
            string sqlComposer = "SELECT * FROM composer WHERE nomPlanete = @planete AND numeroMission = @numero";
            string sqlMembre = "SELECT * FROM membre";
            string sqlMilitaire = "SELECT * FROM Militaire";
            string sqlCivil = "SELECT * FROM Civil";
            string sqlObjectif = "SELECT * FROM ObjectifCapture WHERE nomPlanete = @planete AND numeroMission = @numero";
            string sqlSomme = $"SELECT SUM(montant) FROM Depense WHERE nomPlanete = '{planeteMission}' AND numeroMission = {numeroMission}";


            // On déclare les adaptateurs en haut pour pouvoir les nettoyer proprement
            SQLiteDataAdapter daMission = null;
            SQLiteDataAdapter daComposer = null;
            SQLiteDataAdapter daMembre = null;
            SQLiteDataAdapter daMilitaire = null;
            SQLiteDataAdapter daCivil = null;
            SQLiteDataAdapter daObjectif = null;

            try
            {
                //--- Table Depense ---
                SQLiteDataAdapter da = new SQLiteDataAdapter(sqlSomme, Connexion.Connec);
                da.Fill(MesDatas.DsGlobal, "Depense");
                // --- Table Mission ---
                daMission = new SQLiteDataAdapter(sqlMission, Connexion.Connec);
                daMission.SelectCommand.Parameters.AddWithValue("@planete", planeteMission);
                daMission.SelectCommand.Parameters.AddWithValue("@numero", numeroMission);
                daMission.Fill(ProjetStargate.MesDatas.DsGlobal, "Mission");

                // --- Table Composer ---
                daComposer = new SQLiteDataAdapter(sqlComposer, Connexion.Connec);
                daComposer.SelectCommand.Parameters.AddWithValue("@planete", planeteMission);
                daComposer.SelectCommand.Parameters.AddWithValue("@numero", numeroMission);
                daComposer.Fill(ProjetStargate.MesDatas.DsGlobal, "Composer");

                // --- Table Membre ---
                daMembre = new SQLiteDataAdapter(sqlMembre, Connexion.Connec);
                daMembre.Fill(ProjetStargate.MesDatas.DsGlobal, "Membre");

                // --- Table Militaire ---
                daMilitaire = new SQLiteDataAdapter(sqlMilitaire, Connexion.Connec);
                daMilitaire.Fill(ProjetStargate.MesDatas.DsGlobal, "Militaire");

                // --- Table Civil ---
                daCivil = new SQLiteDataAdapter(sqlCivil, Connexion.Connec);
                daCivil.Fill(ProjetStargate.MesDatas.DsGlobal, "Civil");

                // --- Table ObjectifCapture ---
                daObjectif = new SQLiteDataAdapter(sqlObjectif, Connexion.Connec);
                daObjectif.SelectCommand.Parameters.AddWithValue("@planete", planeteMission);
                daObjectif.SelectCommand.Parameters.AddWithValue("@numero", numeroMission);
                daObjectif.Fill(ProjetStargate.MesDatas.DsGlobal, "ObjectifCapture");
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Erreur lors du chargement des données en mode déconnecté : " + ex.Message);
            }

        }

        private string ChercherImage(string matriculeDuMembre)
        {
            // 1. On cherche d'abord dans la table Militaire du DataSet
            DataRow[] lignesMilitaires = MesDatas.DsGlobal.Tables["Militaire"].Select("matriculeMembre = '" + matriculeDuMembre + "'");

            if (lignesMilitaires.Length > 0)
            {
                //icone militaire
                return Path.Combine(Application.StartupPath, @"..\..\visionMission\iconeMembre\militaire.png");
            }

            // 2. Si on n'a rien trouvé, on cherche dans la table Civil du DataSet
            DataRow[] lignesCiviles = MesDatas.DsGlobal.Tables["Civil"].Select("matriculeMembre = '" + matriculeDuMembre + "'");

            if (lignesCiviles.Length > 0)
            {
                //icone civil
                return Path.Combine(Application.StartupPath, @"..\..\visionMission\iconeMembre\civil.png");
            }

            // 3. Si le matricule n'est dans aucune des deux sous-tables
            return "Inconnu";
        }
        private void visionMission_Load(object sender, EventArgs e)
        {
            ChargerDonneesDeconnectees(planeteMission, int.Parse(numeroMission));
            lblSolde.Text += MesDatas.DsGlobal.Tables["Depense"].Rows[0][0].ToString() + " €";
            txtFeuilleRoute.Text = MesDatas.DsGlobal.Tables["Mission"].Rows[0]["feuilleDeRoute"].ToString();

            //Chargement des membre 
            flowMembre.Controls.Clear();

            foreach (DataRow ligne in MesDatas.DsGlobal.Tables["Composer"].Rows)
            {
                string matricule = ligne["matriculeMembre"].ToString();
                string nom = "";
                string prenom = "";

                DataRow[] lignesTrouvees = MesDatas.DsGlobal.Tables["Membre"].Select("matricule = '" + matricule + "'");
                if (lignesTrouvees.Length > 0)
                {
                    nom = lignesTrouvees[0]["nom"].ToString();
                    prenom = lignesTrouvees[0]["prenom"].ToString();
                    
                }
                nom += " " + prenom;
                membreEquipe membre = new membreEquipe(ChercherImage(matricule), nom);
                string matriculeChef = MesDatas.DsGlobal.Tables["Mission"].Rows[0]["matriculeChef"].ToString();
                if (matricule == matriculeChef)
                {
                    membre.BackColor = Color.Green;
                }
                membre.Margin = new System.Windows.Forms.Padding(5, 10, 5, 10);

                flowMembre.Controls.Add(membre);
            }
        }
    }
}