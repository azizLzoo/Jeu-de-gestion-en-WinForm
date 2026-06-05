using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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
        private string ObtenirCheminDossierImages()
        {
            // 1. On récupère le dossier où l'application s'exécute (ex: UcPlantete/bin/Debug)
            string dossierExecution = AppDomain.CurrentDomain.BaseDirectory;

            // 2. On remonte les dossiers parents jusqu'à trouver la racine de ton projet "sae-stargate"
            DirectoryInfo dossierParent = Directory.GetParent(dossierExecution);

            while (dossierParent != null && dossierParent.Name != "sae-stargate")
            {
                dossierParent = dossierParent.Parent;
            }

            // 3. Si on a trouvé le dossier racine, on combine avec le chemin des images
            if (dossierParent != null)
            {
                return Path.Combine(dossierParent.FullName, "ressources", "imagePlanète");
            }

            // Sécurité au cas où : retourne le dossier d'exécution par défaut
            return dossierExecution;
        }
        // Constructeur avec paramètres
        public UcPlanete(string nom, double temperature, double gravite, int databaz)
        {
            InitializeComponent();

            lblNom.Text = nom;
            lblTemp.Text = "🌡️ " + temperature + "°";
            lblGravite.Text = "Gravité : " + gravite;
            string dossierImages = ObtenirCheminDossierImages();
            string cheminCompletImage = Path.Combine(dossierImages, nom + ".png");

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
                picPlanete.Image = Image.FromFile(cheminCompletImage);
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
