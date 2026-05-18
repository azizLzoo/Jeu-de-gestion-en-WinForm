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
            this.SuspendLayout();
            // 
            // btnMission
            // 
            this.btnMission.Location = new System.Drawing.Point(62, 0);
            this.btnMission.Name = "btnMission";
            this.btnMission.Size = new System.Drawing.Size(201, 65);
            this.btnMission.TabIndex = 0;
            this.btnMission.Text = "Nouvelle mission";
            this.btnMission.UseVisualStyleBackColor = true;
            this.btnMission.Click += new System.EventHandler(this.btnMission_Click);
            // 
            // btnInfo
            // 
            this.btnInfo.Location = new System.Drawing.Point(257, 0);
            this.btnInfo.Name = "btnInfo";
            this.btnInfo.Size = new System.Drawing.Size(187, 65);
            this.btnInfo.TabIndex = 1;
            this.btnInfo.Text = "Infos planètes";
            this.btnInfo.UseVisualStyleBackColor = true;
            // 
            // btnTableau
            // 
            this.btnTableau.Location = new System.Drawing.Point(441, 0);
            this.btnTableau.Name = "btnTableau";
            this.btnTableau.Size = new System.Drawing.Size(210, 97);
            this.btnTableau.TabIndex = 2;
            this.btnTableau.Text = "Tableau de bord";
            this.btnTableau.UseVisualStyleBackColor = true;
            // 
            // btnRace
            // 
            this.btnRace.Location = new System.Drawing.Point(648, 0);
            this.btnRace.Name = "btnRace";
            this.btnRace.Size = new System.Drawing.Size(239, 65);
            this.btnRace.TabIndex = 3;
            this.btnRace.Text = "Découverte des races";
            this.btnRace.UseVisualStyleBackColor = true;
            // 
            // cboAllie
            // 
            this.cboAllie.AutoSize = true;
            this.cboAllie.Location = new System.Drawing.Point(914, 0);
            this.cboAllie.Name = "cboAllie";
            this.cboAllie.Size = new System.Drawing.Size(161, 29);
            this.cboAllie.TabIndex = 4;
            this.cboAllie.Text = "Races alliés";
            this.cboAllie.UseVisualStyleBackColor = true;
            // 
            // cboEnnemi
            // 
            this.cboEnnemi.AutoSize = true;
            this.cboEnnemi.Location = new System.Drawing.Point(914, 36);
            this.cboEnnemi.Name = "cboEnnemi";
            this.cboEnnemi.Size = new System.Drawing.Size(192, 29);
            this.cboEnnemi.TabIndex = 5;
            this.cboEnnemi.Text = "Races ennemis";
            this.cboEnnemi.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1124, 696);
            this.Controls.Add(this.cboEnnemi);
            this.Controls.Add(this.cboAllie);
            this.Controls.Add(this.btnRace);
            this.Controls.Add(this.btnTableau);
            this.Controls.Add(this.btnInfo);
            this.Controls.Add(this.btnMission);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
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
    }
}

