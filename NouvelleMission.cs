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

namespace ProjetStargate
{
    public partial class NouvelleMission : Form
    {
        public string nomMission { get; set; }
        public string chef { get; set; }
        public int numero { get; set; }
        public string matricule { get; set; }
        public string planete { get; set; }
        public NouvelleMission()
        {
            InitializeComponent();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void grpMission_Enter(object sender, EventArgs e)
        {

        }

        private void NouvelleMission_Load(object sender, EventArgs e)
        {
            //this.Size = new Size(1088, 1054);
            string sqlPlanete = "SELECT nom FROM Planete";
            string sqlChef = "SELECT mi.matriculeMembre, m.nom || ' ' || m.prenom || ' - ' || mi.grade AS name FROM membre m JOIN Militaire mi ON m.matricule = mi.matriculeMembre";
            try
            {
                //cbo Planète
                SQLiteDataAdapter da = new SQLiteDataAdapter(sqlPlanete, Connexion.Connec);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow row = dt.NewRow();
                row["nom"] = "Selectionnez une planète";
                dt.Rows.InsertAt(row, 0);
                cboPlanete.DataSource = dt;
                cboPlanete.DisplayMember = "nom";

                //combobox chef
                SQLiteDataAdapter daChef = new SQLiteDataAdapter(sqlChef, Connexion.Connec);
                DataTable dtChef = new DataTable();
                daChef.Fill(dtChef);
                DataRow row1 = dtChef.NewRow();
                row1["name"] = "Selectionnez un chef";
                dtChef.Rows.InsertAt(row1, 0);
                cboChefMission.DataSource = dtChef;
                cboChefMission.DisplayMember = "name";
                cboChefMission.ValueMember = "matriculeMembre";
            }
            catch(SQLiteException err)
            {
                MessageBox.Show(err.Message);
            }
            errorProvider1.SetError(cboPlanete, "Veuillez selectionner une planète");
        }

        private void cboPlanete_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPlanete.SelectedIndex == 0)
            {
                label1.Text = "";
                return;
            }
            string sqlNomMission = $"SELECT MAX(numero) from Mission WHERE nomPlanete = '{cboPlanete.Text}'";
            try
            {
                SQLiteCommand cmd = new SQLiteCommand(sqlNomMission, Connexion.Connec);
                if(cmd.ExecuteScalar() == null || cmd.ExecuteScalar() == DBNull.Value)
                {
                    numero = 1;
                }
                else
                {
                    numero = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                }
                if (cboPlanete.SelectedIndex != 0)
                {
                    label1.Text = $"{cboPlanete.Text} - {numero.ToString()}";
                    label1.Visible = true;
                }

            }
            catch (SQLiteException err)
            {
                MessageBox.Show(err.Message);
            }
            if(cboPlanete.SelectedIndex != 0)
            {
                errorProvider1.Clear();
            }
        }

        private void lblNomMission_Click(object sender, EventArgs e)
        {

        }

        private void lblPlanete_Click(object sender, EventArgs e)
        {

        }

        

       

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void cboChefMission_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboChefMission.SelectedIndex == 0)
            {
                lblNomChef.Text = "";
                return;
            }

            string verif = @"SELECT COUNT(*) 
                 FROM Mission 
                 WHERE matriculeChef = @matricule
                 AND dateRetour >= date('now')";
            int vrai = 0;
            try
            {
                SQLiteCommand cmd = new SQLiteCommand(verif, Connexion.Connec);
                cmd.Parameters.AddWithValue("@matricule", cboChefMission.SelectedValue.ToString());
                vrai = Convert.ToInt32(cmd.ExecuteScalar());

                if (vrai > 0)
                {
                    MessageBox.Show("Ce commandant est déjà en mission !", "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    chef = cboChefMission.Text;
                    matricule = cboChefMission.SelectedValue.ToString();
                    if (cboChefMission.SelectedIndex != 0)
                    {
                        lblNomChef.Text = cboChefMission.Text;
                        lblNomChef.Visible = true;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEtape_Click(object sender, EventArgs e)
        {
            if (cboPlanete.SelectedIndex != 0 && cboChefMission.SelectedIndex != 0)
            {
                this.nomMission = label1.Text;
                this.planete = cboPlanete.Text;
                this.DialogResult = DialogResult.OK;
                
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
