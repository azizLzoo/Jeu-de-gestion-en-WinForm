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
                cboChefMission.DataSource = dtChef;
                cboChefMission.DisplayMember = "name";
                cboChefMission.ValueMember = "matriculeMembre";
            }
            catch(SQLiteException err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void cboPlanete_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            string sqlNomMission = $"SELECT numero from Mission WHERE nomPlanete = '{cboPlanete.Text}'";
            int numero;
            try
            {
                SQLiteCommand cmd = new SQLiteCommand(sqlNomMission, Connexion.Connec);
                if(cmd.ExecuteScalar() == null)
                {
                    numero = 1;
                }
                else
                {
                    numero = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                }
                if (cboPlanete.SelectedIndex != 0)
                {
                    lblNomMission.Text = $"Nom de mission:    {cboPlanete.Text} - {numero.ToString()}";
                }

            }
            catch (SQLiteException err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void lblNomMission_Click(object sender, EventArgs e)
        {

        }

        private void lblPlanete_Click(object sender, EventArgs e)
        {

        }
    }
}
