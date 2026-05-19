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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            txtLogin.Select();
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text !="")
            {
                try
                {
                    //Récupération du mot de passe en fonction du login
                    string sql = $"SELECT mdp FROM Admin WHERE login = '{txtLogin.Text}'";
                    SQLiteCommand cmd = new SQLiteCommand(sql, Connexion.Connec);
                    object resultat = cmd.ExecuteScalar();
                    //Test si la requête a renvoyé un résultat non null
                    if (resultat != DBNull.Value && resultat != null)
                    {
                        string mdpStocke = resultat.ToString();
                        //Vérification du mot de passe
                        bool valide = BCrypt.Net.BCrypt.Verify(txtMdp.Text, mdpStocke);//Résultat de l'authentification
                        if (valide)
                        {
                            MessageBox.Show("Accès autorisé", "Authentification");
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Accès refusé.\nLe mot de passe ne corespond pas.", "Authentification");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Le login n'existe pas");
                    }
                }
                catch (SQLiteException err)
                {
                    MessageBox.Show(err.Message);
                }
            }
            else
            {
                MessageBox.Show("Saisissez un login");
            }
        }

        private void txtLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 13)
            {
                e.Handled = true;
                txtMdp.Focus();
            }
        }
    }
}
