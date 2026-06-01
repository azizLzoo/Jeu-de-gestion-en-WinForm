namespace ProjetStargate
{
    partial class visionMission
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
            this.picMission = new System.Windows.Forms.PictureBox();
            this.lblNomMission = new System.Windows.Forms.Label();
            this.lblDateDepart = new System.Windows.Forms.Label();
            this.lblDateRetour = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.grpFeuilleRoute = new System.Windows.Forms.GroupBox();
            this.txtFeuilleRoute = new System.Windows.Forms.TextBox();
            this.lblSolde = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.flowMembre = new System.Windows.Forms.FlowLayoutPanel();
            this.grpObjectif = new System.Windows.Forms.GroupBox();
            this.txtObjectif = new System.Windows.Forms.TextBox();
            this.picJournal = new System.Windows.Forms.PictureBox();
            this.lblJournal = new System.Windows.Forms.Label();
            this.lblChef = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picMission)).BeginInit();
            this.grpFeuilleRoute.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpObjectif.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picJournal)).BeginInit();
            this.SuspendLayout();
            // 
            // picMission
            // 
            this.picMission.ImageLocation = "";
            this.picMission.Location = new System.Drawing.Point(30, 45);
            this.picMission.Name = "picMission";
            this.picMission.Size = new System.Drawing.Size(233, 201);
            this.picMission.TabIndex = 1;
            this.picMission.TabStop = false;
            // 
            // lblNomMission
            // 
            this.lblNomMission.AutoSize = true;
            this.lblNomMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomMission.Location = new System.Drawing.Point(298, 45);
            this.lblNomMission.Name = "lblNomMission";
            this.lblNomMission.Size = new System.Drawing.Size(212, 61);
            this.lblNomMission.TabIndex = 2;
            this.lblNomMission.Text = "Mission";
            // 
            // lblDateDepart
            // 
            this.lblDateDepart.AutoSize = true;
            this.lblDateDepart.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateDepart.Location = new System.Drawing.Point(300, 120);
            this.lblDateDepart.Name = "lblDateDepart";
            this.lblDateDepart.Size = new System.Drawing.Size(339, 51);
            this.lblDateDepart.TabIndex = 3;
            this.lblDateDepart.Text = "Date de départ : ";
            // 
            // lblDateRetour
            // 
            this.lblDateRetour.AutoSize = true;
            this.lblDateRetour.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateRetour.Location = new System.Drawing.Point(300, 195);
            this.lblDateRetour.Name = "lblDateRetour";
            this.lblDateRetour.Size = new System.Drawing.Size(472, 51);
            this.lblDateRetour.TabIndex = 4;
            this.lblDateRetour.Text = "Date de retour prévue : ";
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBudget.Location = new System.Drawing.Point(1067, 120);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(182, 51);
            this.lblBudget.TabIndex = 5;
            this.lblBudget.Text = "Budget :";
            // 
            // grpFeuilleRoute
            // 
            this.grpFeuilleRoute.Controls.Add(this.txtFeuilleRoute);
            this.grpFeuilleRoute.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFeuilleRoute.Location = new System.Drawing.Point(30, 285);
            this.grpFeuilleRoute.Name = "grpFeuilleRoute";
            this.grpFeuilleRoute.Size = new System.Drawing.Size(1633, 286);
            this.grpFeuilleRoute.TabIndex = 6;
            this.grpFeuilleRoute.TabStop = false;
            this.grpFeuilleRoute.Text = "Feuille de route";
            // 
            // txtFeuilleRoute
            // 
            this.txtFeuilleRoute.Location = new System.Drawing.Point(22, 39);
            this.txtFeuilleRoute.Multiline = true;
            this.txtFeuilleRoute.Name = "txtFeuilleRoute";
            this.txtFeuilleRoute.ReadOnly = true;
            this.txtFeuilleRoute.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFeuilleRoute.Size = new System.Drawing.Size(1592, 241);
            this.txtFeuilleRoute.TabIndex = 0;
            // 
            // lblSolde
            // 
            this.lblSolde.AutoSize = true;
            this.lblSolde.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSolde.Location = new System.Drawing.Point(1067, 195);
            this.lblSolde.Name = "lblSolde";
            this.lblSolde.Size = new System.Drawing.Size(288, 51);
            this.lblSolde.TabIndex = 7;
            this.lblSolde.Text = "Solde restant:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.flowMembre);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(30, 598);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1633, 328);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Membre de l\'équipage";
            // 
            // flowMembre
            // 
            this.flowMembre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.flowMembre.AutoScroll = true;
            this.flowMembre.Location = new System.Drawing.Point(3, 36);
            this.flowMembre.Name = "flowMembre";
            this.flowMembre.Size = new System.Drawing.Size(1611, 286);
            this.flowMembre.TabIndex = 0;
            // 
            // grpObjectif
            // 
            this.grpObjectif.Controls.Add(this.txtObjectif);
            this.grpObjectif.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpObjectif.Location = new System.Drawing.Point(30, 960);
            this.grpObjectif.Name = "grpObjectif";
            this.grpObjectif.Size = new System.Drawing.Size(790, 209);
            this.grpObjectif.TabIndex = 8;
            this.grpObjectif.TabStop = false;
            this.grpObjectif.Text = "Objectifs de capture";
            // 
            // txtObjectif
            // 
            this.txtObjectif.Location = new System.Drawing.Point(22, 39);
            this.txtObjectif.Multiline = true;
            this.txtObjectif.Name = "txtObjectif";
            this.txtObjectif.ReadOnly = true;
            this.txtObjectif.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObjectif.Size = new System.Drawing.Size(720, 164);
            this.txtObjectif.TabIndex = 1;
            // 
            // picJournal
            // 
            this.picJournal.Location = new System.Drawing.Point(1439, 999);
            this.picJournal.Name = "picJournal";
            this.picJournal.Size = new System.Drawing.Size(160, 140);
            this.picJournal.TabIndex = 9;
            this.picJournal.TabStop = false;
            // 
            // lblJournal
            // 
            this.lblJournal.AutoSize = true;
            this.lblJournal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJournal.Location = new System.Drawing.Point(1393, 1142);
            this.lblJournal.Name = "lblJournal";
            this.lblJournal.Size = new System.Drawing.Size(256, 37);
            this.lblJournal.TabIndex = 10;
            this.lblJournal.Text = "Journal de bord";
            // 
            // lblChef
            // 
            this.lblChef.AutoSize = true;
            this.lblChef.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChef.Location = new System.Drawing.Point(1067, 45);
            this.lblChef.Name = "lblChef";
            this.lblChef.Size = new System.Drawing.Size(142, 61);
            this.lblChef.TabIndex = 11;
            this.lblChef.Text = "Chef";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(885, 1022);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(148, 88);
            this.button1.TabIndex = 12;
            this.button1.Text = "Accueil";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1101, 1022);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(148, 88);
            this.button2.TabIndex = 13;
            this.button2.Text = "PDF";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // visionMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1692, 1181);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblChef);
            this.Controls.Add(this.lblJournal);
            this.Controls.Add(this.picJournal);
            this.Controls.Add(this.grpObjectif);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblSolde);
            this.Controls.Add(this.grpFeuilleRoute);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.lblDateRetour);
            this.Controls.Add(this.lblDateDepart);
            this.Controls.Add(this.lblNomMission);
            this.Controls.Add(this.picMission);
            this.Name = "visionMission";
            this.Text = "VisionMission";
            this.Load += new System.EventHandler(this.visionMission_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picMission)).EndInit();
            this.grpFeuilleRoute.ResumeLayout(false);
            this.grpFeuilleRoute.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.grpObjectif.ResumeLayout(false);
            this.grpObjectif.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picJournal)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picMission;
        private System.Windows.Forms.Label lblNomMission;
        private System.Windows.Forms.Label lblDateDepart;
        private System.Windows.Forms.Label lblDateRetour;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.GroupBox grpFeuilleRoute;
        private System.Windows.Forms.TextBox txtFeuilleRoute;
        private System.Windows.Forms.Label lblSolde;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grpObjectif;
        private System.Windows.Forms.TextBox txtObjectif;
        private System.Windows.Forms.PictureBox picJournal;
        private System.Windows.Forms.Label lblJournal;
        private System.Windows.Forms.Label lblChef;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.FlowLayoutPanel flowMembre;
    }
}

