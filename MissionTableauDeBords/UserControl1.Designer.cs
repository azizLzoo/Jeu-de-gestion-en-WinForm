namespace ProjetStargate
{
    partial class UserControl1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNom = new System.Windows.Forms.Label();
            this.lblDateDebut = new System.Windows.Forms.Label();
            this.lblDateFin = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.lblChef = new System.Windows.Forms.Label();
            this.picLoupe = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pic = new System.Windows.Forms.PictureBox();
            this.lblStatut = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picLoupe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Calibri", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.ForeColor = System.Drawing.Color.Cyan;
            this.lblNom.Location = new System.Drawing.Point(244, 18);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(104, 53);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "nom";
            // 
            // lblDateDebut
            // 
            this.lblDateDebut.AutoSize = true;
            this.lblDateDebut.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateDebut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(212)))), ((int)(((byte)(227)))));
            this.lblDateDebut.Location = new System.Drawing.Point(246, 84);
            this.lblDateDebut.Name = "lblDateDebut";
            this.lblDateDebut.Size = new System.Drawing.Size(164, 39);
            this.lblDateDebut.TabIndex = 2;
            this.lblDateDebut.Text = "Date début";
            // 
            // lblDateFin
            // 
            this.lblDateFin.AutoSize = true;
            this.lblDateFin.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateFin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(212)))), ((int)(((byte)(227)))));
            this.lblDateFin.Location = new System.Drawing.Point(864, 84);
            this.lblDateFin.Name = "lblDateFin";
            this.lblDateFin.Size = new System.Drawing.Size(120, 39);
            this.lblDateFin.TabIndex = 3;
            this.lblDateFin.Text = "Date fin";
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBudget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(212)))), ((int)(((byte)(227)))));
            this.lblBudget.Location = new System.Drawing.Point(864, 141);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(147, 39);
            this.lblBudget.TabIndex = 4;
            this.lblBudget.Text = "Budget   : ";
            // 
            // lblChef
            // 
            this.lblChef.AutoSize = true;
            this.lblChef.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChef.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(212)))), ((int)(((byte)(227)))));
            this.lblChef.Location = new System.Drawing.Point(246, 141);
            this.lblChef.Name = "lblChef";
            this.lblChef.Size = new System.Drawing.Size(77, 39);
            this.lblChef.TabIndex = 5;
            this.lblChef.Text = "Chef";
            // 
            // picLoupe
            // 
            this.picLoupe.BackColor = System.Drawing.Color.Transparent;
            this.picLoupe.BackgroundImage = global::MissionTableauDeBords.Properties.Resources.loupe;
            this.picLoupe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLoupe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLoupe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picLoupe.Location = new System.Drawing.Point(1173, 70);
            this.picLoupe.Name = "picLoupe";
            this.picLoupe.Size = new System.Drawing.Size(128, 110);
            this.picLoupe.TabIndex = 6;
            this.picLoupe.TabStop = false;
            this.picLoupe.Click += new System.EventHandler(this.pictureBox2_Click);
            this.picLoupe.MouseEnter += new System.EventHandler(this.picLoupe_MouseEnter);
            this.picLoupe.MouseLeave += new System.EventHandler(this.picLoupe_MouseLeave_1);
            this.picLoupe.MouseHover += new System.EventHandler(this.picLoupe_MouseHover);
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(183)))), ((int)(((byte)(255)))));
            this.pictureBox4.Location = new System.Drawing.Point(0, 0);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(1350, 15);
            this.pictureBox4.TabIndex = 8;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // pic
            // 
            this.pic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic.Image = global::MissionTableauDeBords.Properties.Resources.Artemis;
            this.pic.ImageLocation = "";
            this.pic.Location = new System.Drawing.Point(23, 21);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(195, 178);
            this.pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic.TabIndex = 0;
            this.pic.TabStop = false;
            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Font = new System.Drawing.Font("Calibri", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatut.ForeColor = System.Drawing.Color.Cyan;
            this.lblStatut.Location = new System.Drawing.Point(862, 18);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(129, 53);
            this.lblStatut.TabIndex = 9;
            this.lblStatut.Text = "statut";
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(34)))));
            this.Controls.Add(this.lblStatut);
            this.Controls.Add(this.picLoupe);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.lblChef);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.lblDateFin);
            this.Controls.Add(this.lblDateDebut);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.pic);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(1338, 209);
            this.Load += new System.EventHandler(this.UserControl1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLoupe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblDateDebut;
        private System.Windows.Forms.Label lblDateFin;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Label lblChef;
        private System.Windows.Forms.PictureBox picLoupe;
        private System.Windows.Forms.PictureBox pictureBox4;
        public System.Windows.Forms.Label lblStatut;
    }
}
