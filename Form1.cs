using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        SQLiteConnection cx;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show(Connexion.Connec.State.ToString());
            //MesDatas.DsGlobal();
        }
    }
}
