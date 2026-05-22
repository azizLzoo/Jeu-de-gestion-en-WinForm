namespace ProjetStargate
{
    partial class Form1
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

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnMission = new System.Windows.Forms.Button();
            this.btnInfo = new System.Windows.Forms.Button();
            this.btnTableau = new System.Windows.Forms.Button();
            this.btnRace = new System.Windows.Forms.Button();
            this.cboAllie = new System.Windows.Forms.CheckBox();
            this.cboEnnemi = new System.Windows.Forms.CheckBox();
            this.userControl11 = new MissionTableauDeBords.UserControl1();
            this.pnlPlanete = new System.Windows.Forms.Panel();
            this.ucPlanete1 = new ProjetStargate.UcPlanete();
            this.pnlPlanete.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMission
            // 
            this.btnMission.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.btnMission.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMission.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.btnMission.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMission.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnMission.Location = new System.Drawing.Point(-1, 0);
            this.btnMission.Margin = new System.Windows.Forms.Padding(2);
            this.btnMission.Name = "btnMission";
            this.btnMission.Size = new System.Drawing.Size(230, 42);
            this.btnMission.TabIndex = 0;
            this.btnMission.Text = "Nouvelle mission";
            this.btnMission.UseVisualStyleBackColor = false;
            this.btnMission.Click += new System.EventHandler(this.btnMission_Click);
            // 
            // btnInfo
            // 
            this.btnInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.btnInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInfo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.btnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnInfo.Location = new System.Drawing.Point(228, 0);
            this.btnInfo.Margin = new System.Windows.Forms.Padding(2);
            this.btnInfo.Name = "btnInfo";
            this.btnInfo.Size = new System.Drawing.Size(138, 42);
            this.btnInfo.TabIndex = 1;
            this.btnInfo.Text = "Infos";
            this.btnInfo.UseVisualStyleBackColor = false;
            this.btnInfo.Click += new System.EventHandler(this.btnInfo_Click);
            // 
            // btnTableau
            // 
            this.btnTableau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.btnTableau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTableau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.btnTableau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableau.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTableau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnTableau.Location = new System.Drawing.Point(366, 0);
            this.btnTableau.Margin = new System.Windows.Forms.Padding(2);
            this.btnTableau.Name = "btnTableau";
            this.btnTableau.Size = new System.Drawing.Size(289, 65);
            this.btnTableau.TabIndex = 2;
            this.btnTableau.Text = "Tableau de bord";
            this.btnTableau.UseVisualStyleBackColor = false;
            this.btnTableau.Click += new System.EventHandler(this.btnTableau_Click);
            // 
            // btnRace
            // 
            this.btnRace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.btnRace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRace.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.btnRace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRace.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnRace.Location = new System.Drawing.Point(655, 0);
            this.btnRace.Margin = new System.Windows.Forms.Padding(2);
            this.btnRace.Name = "btnRace";
            this.btnRace.Size = new System.Drawing.Size(310, 42);
            this.btnRace.TabIndex = 3;
            this.btnRace.Text = "Découverte des races";
            this.btnRace.UseVisualStyleBackColor = false;
            this.btnRace.Click += new System.EventHandler(this.btnRace_Click);
            // 
            // cboAllie
            // 
            this.cboAllie.AutoSize = true;
            this.cboAllie.BackColor = System.Drawing.Color.Transparent;
            this.cboAllie.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cboAllie.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.075F);
            this.cboAllie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.cboAllie.Location = new System.Drawing.Point(659, 79);
            this.cboAllie.Margin = new System.Windows.Forms.Padding(2);
            this.cboAllie.Name = "cboAllie";
            this.cboAllie.Size = new System.Drawing.Size(123, 24);
            this.cboAllie.TabIndex = 4;
            this.cboAllie.Text = "Races alliés";
            this.cboAllie.UseVisualStyleBackColor = false;
            this.cboAllie.Visible = false;
            // 
            // cboEnnemi
            // 
            this.cboEnnemi.AutoSize = true;
            this.cboEnnemi.BackColor = System.Drawing.Color.Transparent;
            this.cboEnnemi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cboEnnemi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.075F);
            this.cboEnnemi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.cboEnnemi.Location = new System.Drawing.Point(809, 79);
            this.cboEnnemi.Margin = new System.Windows.Forms.Padding(2);
            this.cboEnnemi.Name = "cboEnnemi";
            this.cboEnnemi.Size = new System.Drawing.Size(147, 24);
            this.cboEnnemi.TabIndex = 5;
            this.cboEnnemi.Text = "Races ennemis";
            this.cboEnnemi.UseVisualStyleBackColor = false;
            this.cboEnnemi.Visible = false;
            // 
            // userControl11
            // 
            this.userControl11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(34)))));
            this.userControl11.Location = new System.Drawing.Point(128, 103);
            this.userControl11.Margin = new System.Windows.Forms.Padding(1);
            this.userControl11.Name = "userControl11";
            this.userControl11.Size = new System.Drawing.Size(724, 134);
            this.userControl11.TabIndex = 6;
            this.userControl11.Load += new System.EventHandler(this.userControl11_Load);
            // 
            // pnlPlanete
            // 
            this.pnlPlanete.AutoScroll = true;
            this.pnlPlanete.BackColor = System.Drawing.Color.Black;
            this.pnlPlanete.Controls.Add(this.ucPlanete1);
            this.pnlPlanete.Location = new System.Drawing.Point(0, 39);
            this.pnlPlanete.Name = "pnlPlanete";
            this.pnlPlanete.Size = new System.Drawing.Size(966, 493);
            this.pnlPlanete.TabIndex = 7;
            this.pnlPlanete.Visible = false;
            // 
            // ucPlanete1
            // 
            this.ucPlanete1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(34)))));
            this.ucPlanete1.Location = new System.Drawing.Point(-1, -81);
            this.ucPlanete1.Name = "ucPlanete1";
            this.ucPlanete1.Size = new System.Drawing.Size(966, 260);
            this.ucPlanete1.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::ProjetStargate.Properties.Resources.cockpit;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(965, 528);
            this.Controls.Add(this.cboAllie);
            this.Controls.Add(this.cboEnnemi);
            this.Controls.Add(this.btnMission);
            this.Controls.Add(this.btnRace);
            this.Controls.Add(this.btnInfo);
            this.Controls.Add(this.btnTableau);
            this.Controls.Add(this.pnlPlanete);
            this.Controls.Add(this.userControl11);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlPlanete.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnMission;
        private System.Windows.Forms.Button btnInfo;
        private System.Windows.Forms.Button btnTableau;
        private System.Windows.Forms.Button btnRace;
        private System.Windows.Forms.CheckBox cboAllie;
        private System.Windows.Forms.CheckBox cboEnnemi;
        private MissionTableauDeBords.UserControl1 userControl11;
        private System.Windows.Forms.Panel pnlPlanete;
        private UcPlanete ucPlanete1;
    }
}

