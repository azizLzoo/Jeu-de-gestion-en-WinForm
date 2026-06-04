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

        public visionMission()
        {
            InitializeComponent();
        }
        private string numeroMission;
        private string planeteMission;

        public visionMission(string image, string nom, string budget, string dateDebut, string dateFin, string chef, string planete, string numero)
        {
            InitializeComponent();
            lblNomMission.Text = nom;
            lblBudget.Text += budget;
            lblDateDepart.Text += dateDebut;
            lblDateRetour.Text += dateFin;
            lblChef.Text += chef;

            this.planeteMission = planete;
            this.numeroMission = numero;
        }
        private void ChargerDonneesDeconnectees(string planeteMission, int numeroMission)
        {
            //On nettoie le DataSet avant de recharger la mission spécifique
            MesDatas.DsGlobal.Clear();

            string sqlMission = "SELECT * FROM Mission WHERE nomPlanete = @planete AND numero = @numero";
            string sqlComposer = "SELECT * FROM composer WHERE nomPlanete = @planete AND numeroMission = @numero";
            string sqlMembre = "SELECT * FROM membre";
            string sqlMilitaire = "SELECT * FROM Militaire";
            string sqlCivil = "SELECT * FROM Civil";
            string sqlObjectif = "SELECT * FROM ObjectifCapture WHERE nomPlanete = @planete AND numeroMission = @numero";
            string sqlEspece = "SELECT * FROM Espece";
            string sqlJournal = "SELECT * FROM JournalDeBord WHERE nomPlanete = @planete AND numero = @numero ORDER BY dateJ";
            string sqlContact = "SELECT c.dateC, c.sommeVersee, c.appreciation, i.nomCode FROM Contact c, Informateur i WHERE c.nomCodeInformateur = i.nomCode AND c.nomPlanete = @planete AND c.numeroMission = @numero";
            string sqlDepense = "SELECT d.id AS N°, d.dateD AS Date, d.motif AS Motif, d.montant AS Montant, t.libelle AS TypeDepense FROM Depense d, TypeDepense t WHERE d.idTypeDepense = t.id AND d.nomPlanete = @planete AND d.numeroMission = @numero";
            SQLiteDataAdapter daEspece = new SQLiteDataAdapter(sqlEspece, Connexion.Connec);

            SQLiteDataAdapter daJournal = null;
            SQLiteDataAdapter daContact = null;
            SQLiteDataAdapter daDepense = null;
            SQLiteDataAdapter daMission = null;
            SQLiteDataAdapter daComposer = null;
            SQLiteDataAdapter daMembre = null;
            SQLiteDataAdapter daMilitaire = null;
            SQLiteDataAdapter daCivil = null;
            SQLiteDataAdapter daObjectif = null;

            try
            {
                // ---table journal de bord---
                daJournal = new SQLiteDataAdapter(sqlJournal, Connexion.Connec);
                daJournal.SelectCommand.Parameters.AddWithValue("@planete", planeteMission);
                daJournal.SelectCommand.Parameters.AddWithValue("@numero", numeroMission);
                daJournal.Fill(MesDatas.DsGlobal, "JournalDeBord");

                // ---table contact---
                daContact = new SQLiteDataAdapter(sqlContact, Connexion.Connec);
                daContact.SelectCommand.Parameters.AddWithValue("@planete", planeteMission);
                daContact.SelectCommand.Parameters.AddWithValue("@numero", numeroMission);
                daContact.Fill(MesDatas.DsGlobal, "Contact");

                // ---table depense---
                daDepense = new SQLiteDataAdapter(sqlDepense, Connexion.Connec);
                daDepense.SelectCommand.Parameters.AddWithValue("@planete", planeteMission);
                daDepense.SelectCommand.Parameters.AddWithValue("@numero", numeroMission);
                daDepense.Fill(MesDatas.DsGlobal, "Depense");

                //---table espece---
                daEspece.Fill(MesDatas.DsGlobal, "Espece");
                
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
            DataRow[] lignesMilitaires = MesDatas.DsGlobal.Tables["Militaire"].Select("matriculeMembre = '" + matriculeDuMembre + "'");

            if (lignesMilitaires.Length > 0)
            {
                //icone militaire
                return Path.Combine(Application.StartupPath, @"..\..\visionMission\iconeMembre\militaire.png");
            }

            DataRow[] lignesCiviles = MesDatas.DsGlobal.Tables["Civil"].Select("matriculeMembre = '" + matriculeDuMembre + "'");

            if (lignesCiviles.Length > 0)
            {
                //icone civil
                return Path.Combine(Application.StartupPath, @"..\..\visionMission\iconeMembre\civil.png");
            }

            //Si le matricule n'est dans aucune des deux sous-tables
            return "Inconnu";
        }
        private void visionMission_Load(object sender, EventArgs e)
        {
            ChargerDonneesDeconnectees(planeteMission, int.Parse(numeroMission));
          //  lblSolde.Text += MesDatas.DsGlobal.Tables["Depense"].Rows[0][0].ToString() + " €";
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


            //charger les objectifs
            foreach (DataRow ligneObjectif in MesDatas.DsGlobal.Tables["ObjectifCapture"].Rows)
            {
                string idEspece = ligneObjectif["idEspeceEnnemi"].ToString();
                int objectif = Convert.ToInt32(ligneObjectif["objectif"]);

                // Chercher le nom de l'espèce
                DataRow[] espece = MesDatas.DsGlobal.Tables["Espece"].Select("id = " + idEspece);
                string nomEspece = espece != null && espece.Length > 0 ? espece[0]["nom"].ToString() : idEspece;

                txtObjectif.Text += nomEspece + " --> " + objectif + " prise(s)\r\n";
            }


            //charger le budget
            int budget = Convert.ToInt32(MesDatas.DsGlobal.Tables["Mission"].Rows[0]["budget"]);
            int depenses = 0;

            // On demande à C# de faire la somme automatique de la colonne "Montant"
            object totalObtenu = MesDatas.DsGlobal.Tables["Depense"].Compute("SUM(Montant)", "");

            if (totalObtenu != DBNull.Value)
            {
                depenses = Convert.ToInt32(totalObtenu);
            }

            int solde = budget - depenses;
            lblSolde.Text = "Solde restant : " + solde + " €";
            if (solde < 0) lblSolde.ForeColor = Color.Red;
        }

        private BindingSource bsJournal = new BindingSource();

        private void ChargerJournal()
        {
            // Lier le BindingSource à la table JournalDeBord
            bsJournal.DataSource = MesDatas.DsGlobal.Tables["JournalDeBord"];

            // Afficher le premier événement
            AfficherEvenement();
        }

        private void AfficherEvenement()
        {
            if (bsJournal.Count == 0) return;
            DataRowView row = (DataRowView)bsJournal.Current;
            lblDate.Text = row["dateJ"].ToString();
            lblCommentaire.Text = row["commentaires"].ToString();
        }

        // Boutons navigation
       

        private void btnAccueil_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPremier_Click(object sender, EventArgs e)
        {
            bsJournal.MoveFirst();
            AfficherEvenement();
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            bsJournal.MovePrevious();
            AfficherEvenement();
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            bsJournal.MoveNext();
            AfficherEvenement();
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            bsJournal.MoveLast();
            AfficherEvenement();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            grpJournal.Visible = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}