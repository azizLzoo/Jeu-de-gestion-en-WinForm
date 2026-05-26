using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace ProjetStargate
{
    public partial class parametreNouvelleMission : Form
    {
        private NouvelleMission _form;
       
        public parametreNouvelleMission()
        {
            InitializeComponent();
        }

        public parametreNouvelleMission(string nomMission, string chef, NouvelleMission form)
        {
            InitializeComponent();
            dateDepart.MinDate = DateTime.Now;
            dateRetour.MinDate = DateTime.Now;
            lblMission.Text = nomMission;
            lblChef.Text = chef;
            _form = form;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void parametreNouvelleMission_Load(object sender, EventArgs e)
        {
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (nbPrsn.Value > 0 && txtFeuileRoute.Text != "" && txtBudget.Text != "")
            {
                DateTime dateDe = dateDepart.Value;
                string dateD = dateDe.ToString("yyyy-MM-dd");

                DateTime dateRe = dateRetour.Value;
                string dateR = dateRe.ToString("yyyy-MM-dd");

                try
                {
                    string sql = "INSERT INTO Mission VALUES (@planete, @numero, @nbMembre, @dateD, @dateR, @matricule, @feuille, @objectif, @budget)";

                    SQLiteCommand cmd = new SQLiteCommand(sql, Connexion.Connec);
                    cmd.Parameters.AddWithValue("@planete", _form.planete);
                    cmd.Parameters.AddWithValue("@numero", _form.numero);
                    cmd.Parameters.AddWithValue("@nbMembre", nbPrsn.Value);
                    cmd.Parameters.AddWithValue("@dateD", dateD);
                    cmd.Parameters.AddWithValue("@dateR", dateR);
                    cmd.Parameters.AddWithValue("@matricule", _form.matricule);
                    cmd.Parameters.AddWithValue("@feuille", txtFeuileRoute.Text);
                    cmd.Parameters.AddWithValue("@objectif", txtObjectif.Text);
                    cmd.Parameters.AddWithValue("@budget", txtBudget.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Mission créée avec succès !");
                    
                    grpObjectif.Focus();
                    grpObjectif.Visible = true;
                    lblNb.Text = "/" + nbPrsn.Text;
                    lblCompteur.Text = "0";
                    lblDepart.Text = "Date Départ : " + dateDepart.Value.ToString("yyyy-MM-dd");
                    lblRetour.Text = "Date Retour : " + dateRetour.Value.ToString("yyyy-MM-dd");
                    lblDatabaz.Text = "Objectif Databaz : " + txtObjectif.Text;
                    lblBud.Text = "Budget : " + txtBudget.Text;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la création de la mission : " + ex.Message);
                }

            }
            else if(txtBudget.Text =="")
            {
                MessageBox.Show("errur", "veuillez mettre un budget");
            }
        }

        private void dateDepart_ValueChanged(object sender, EventArgs e)
        {
            dateRetour.MinDate= dateDepart.Value;
        }

        private void txtBudget_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }

        private void grpObjectif_Enter(object sender, EventArgs e)
        {
            
            string sqlMembre = "SELECT \r\n    m.matricule,\r\n    m.nom || ' ' || m.prenom || ' - Civil: ' || c.Specialite AS affichage\r\nFROM Membre m\r\nINNER JOIN Civil c ON m.matricule = c.matriculeMembre\r\n\r\nUNION ALL\r\n\r\nSELECT \r\n    m.matricule,\r\n    m.nom || ' ' || m.prenom || ' - Militaire: ' || mil.grade AS affichage\r\nFROM Membre m\r\nINNER JOIN Militaire mil ON m.matricule = mil.matriculeMembre";
            string sqlEspece = "SELECT a.id, a.nom || ' - ' || a.couleur AS affichage FROM Espece a JOIN Ennemi e ON a.id = e.idEspece";
            try
            {
                SQLiteDataAdapter daMembre = new SQLiteDataAdapter(sqlMembre, Connexion.Connec);
                DataTable dtMembre = new DataTable();
                daMembre.Fill(dtMembre);
                DataRow row2 = dtMembre.NewRow();
                row2["affichage"] = "Veuillez selectionner un membre";
                dtMembre.Rows.InsertAt(row2, 0);
                cboAffectation.DataSource = dtMembre;
                cboAffectation.DisplayMember = "affichage";
                cboAffectation.ValueMember = "matricule";

                SQLiteDataAdapter daEspece = new SQLiteDataAdapter(sqlEspece, Connexion.Connec);
                DataTable dtEspece = new DataTable();
               
                daEspece.Fill(dtEspece);
                DataRow row1 = dtEspece.NewRow();
                row1["affichage"] = "Veuillez selectionner une espèce";
                dtEspece.Rows.InsertAt(row1, 0);
                cboCapture.DataSource = dtEspece;
                cboCapture.DisplayMember = "affichage";
                cboCapture.ValueMember = "id";


            }
            catch(SQLiteException err)
            {
                MessageBox.Show(err.Message);
            }
            

        }
        private int compteur = 0;
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            string verif = "SELECT COUNT(*) \r\nFROM Composer c, Mission m\r\nWHERE c.nomPlanete = m.nomPlanete \r\nAND c.numeroMission = m.numero\r\nAND c.matriculeMembre = @matricule\r\nAND m.dateRetour >= date('now')";
            int vrai = 0;
            try
            {
                SQLiteCommand cmd = new SQLiteCommand(verif, Connexion.Connec);
                cmd.Parameters.AddWithValue("@matricule", cboAffectation.SelectedValue.ToString()); 
                vrai = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (SQLiteException err)
            {
                MessageBox.Show(err.Message);
            }
            if (vrai > 0)
            {
                MessageBox.Show("La personne concerné est déjà en mission");
            }
            else if(compteur < nbPrsn.Value && cboAffectation.SelectedIndex != 0) {

                if (lstAffectation.Items.Contains(cboAffectation.SelectedValue))
                {
                    btnEffacer_Click(sender, e);
                    MessageBox.Show("erreur", "Vous avez déjà ajouté cette personne");
                    return;
                }
                txtAffectation.Text += cboAffectation.Text + "\r\n";
                lstAffectation.Items.Add(cboAffectation.SelectedValue);
                cboAffectation.SelectedIndex = 0;
                compteur += 1;
                lblCompteur.Text = compteur.ToString();
                
                
            }
        }
        private Dictionary<string, int> nbCapture = new Dictionary<string, int>();
        private void btnAjouter2_Click(object sender, EventArgs e)
        {
            if (cboCapture.SelectedIndex != 0 && nudCapture.Value > 0)
            {
                string idEspece = cboCapture.SelectedValue.ToString();

                if (nbCapture.ContainsKey(idEspece))
                {
                    MessageBox.Show("Vous avez déjà ajouté cette espèce", "erreur");
                    nbCapture.Clear();
                    txtCapture.Text = "";
                    return;
                }
                txtCapture.Text+= cboCapture.Text + "--> objectif de capture: " + nudCapture.Value.ToString() +"\r\n";
                nbCapture.Add(idEspece, (int)nudCapture.Value);
                cboCapture.SelectedIndex = 0;
                nudCapture.Value = 0;
            }
                
            

        }
        private void btnValiderObjectif_Click(object sender, EventArgs e)
        {
            if (nbCapture.Count >= 0)
            {

                txtCapture.Enabled = false;
                cboCapture.Enabled = false;
                btnAjouter.Enabled = false;
                if (txtAffectation.Enabled == false && txtCapture.Enabled == false)
                {
                    foreach (string matricule in lstAffectation.Items)
                    {
                        string sql2 = $"INSERT INTO composer values ('{_form.planete}', {_form.numero}, '{matricule}')";
                        try
                        {
                            SQLiteCommand cmd2 = new SQLiteCommand(sql2, Connexion.Connec);
                            cmd2.ExecuteNonQuery();
                        }
                        catch (SQLiteException ex)
                        {
                            MessageBox.Show("Erreur lors de l'ajout du membre à la mission : " + ex.Message);
                        }
                    }
                    MessageBox.Show("Equipe crée avec succès", "erreur");

                    foreach (string id in nbCapture.Keys)
                    {
                        string sql = $"INSERT INTO ObjectifCapture values ('{_form.planete}', {_form.numero},{id}, {nbCapture[id]})";
                        try
                        {
                            SQLiteCommand cmd = new SQLiteCommand(sql, Connexion.Connec);
                            cmd.ExecuteNonQuery();
                        }
                        catch (SQLiteException ex)
                        {
                            MessageBox.Show("Erreur lors de l'ajout de l'objectif : " + ex.Message);

                        }
                    }
                    MessageBox.Show("Les objectifs de capture ont bien été ajouté");
                    this.DialogResult = DialogResult.OK;

                }

            }
            else
            {
                txtCapture.Enabled = false;
                cboCapture.Enabled = false;
                btnAjouter.Enabled = false;
                if (txtAffectation.Enabled == false && txtCapture.Enabled == false)
                {
                    foreach (string matricule in lstAffectation.Items)
                    {
                        string sql2 = $"INSERT INTO composer values ('{_form.planete}', {_form.numero}, '{matricule}')";
                        try
                        {
                            SQLiteCommand cmd2 = new SQLiteCommand(sql2, Connexion.Connec);
                            cmd2.ExecuteNonQuery();
                        }
                        catch (SQLiteException ex)
                        {
                            MessageBox.Show("Erreur lors de l'ajout du membre à la mission : " + ex.Message);
                        }
                    }
                    MessageBox.Show("Equipe crée avec succès", "erreur");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(compteur == nbPrsn.Value)
            {
                cboAffectation.Enabled = false;
                btnAjouter.Enabled = false;
                txtAffectation.Enabled = false;
                if (txtAffectation.Enabled == false && txtCapture.Enabled == false)
                {
                    string sql = "";
                }
            }
            else
            {
                MessageBox.Show("erreur", "Le nombre de membre est inférieur à celui obligatoire");
            }

        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            lstAffectation.Items.Clear();
            txtAffectation.Text = "";
            cboAffectation.Enabled = true;
            btnAjouter.Enabled=true;
            compteur = 0;
            lblCompteur.Text = "0";
        }

        private void btnEffacerObjectif_Click(object sender, EventArgs e)
        {
            nbCapture.Clear();
            cboCapture.Enabled = true;
            btnAjouter2.Enabled = true;
            txtCapture.Text = "";
        }

        private void lblCompteur_Click(object sender, EventArgs e)
        {

        }
    }
}
