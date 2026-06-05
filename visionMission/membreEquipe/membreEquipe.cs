using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetStargate
{
    public partial class membreEquipe: UserControl
    {
        public membreEquipe()
        {
            InitializeComponent();
        }

        public membreEquipe(string img, string nom)
        {
            InitializeComponent();
            pic.Image = Image.FromFile(img);
            lblNom.Text = nom;

        }
       
        private void UserControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
