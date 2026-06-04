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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(visionMission));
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
            this.lblJournal = new System.Windows.Forms.Label();
            this.lblChef = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.btnAccueil = new System.Windows.Forms.Button();
            this.picMission = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.grpJournal = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.grpContact = new System.Windows.Forms.GroupBox();
            this.btnPremier = new System.Windows.Forms.Button();
            this.btnPrecedent = new System.Windows.Forms.Button();
            this.btnSuivant = new System.Windows.Forms.Button();
            this.btnDernier = new System.Windows.Forms.Button();
            this.grpDepense = new System.Windows.Forms.GroupBox();
            this.dgvContacts = new System.Windows.Forms.DataGridView();
            this.dgvDepenses = new System.Windows.Forms.DataGridView();
            this.lblSomme = new System.Windows.Forms.Label();
            this.lblDepense = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button7 = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblCommentaire = new System.Windows.Forms.Label();
            this.grpFeuilleRoute.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpObjectif.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMission)).BeginInit();
            this.grpJournal.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.grpContact.SuspendLayout();
            this.grpDepense.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContacts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepenses)).BeginInit();
            this.SuspendLayout();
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
            this.grpFeuilleRoute.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFeuilleRoute.Location = new System.Drawing.Point(30, 285);
            this.grpFeuilleRoute.Name = "grpFeuilleRoute";
            this.grpFeuilleRoute.Size = new System.Drawing.Size(1633, 286);
            this.grpFeuilleRoute.TabIndex = 6;
            this.grpFeuilleRoute.TabStop = false;
            this.grpFeuilleRoute.Text = "Feuille de route";
            // 
            // txtFeuilleRoute
            // 
            this.txtFeuilleRoute.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(30, 577);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1633, 377);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Membre de l\'équipage";
            // 
            // flowMembre
            // 
            this.flowMembre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.flowMembre.AutoScroll = true;
            this.flowMembre.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.flowMembre.Location = new System.Drawing.Point(3, 48);
            this.flowMembre.Name = "flowMembre";
            this.flowMembre.Size = new System.Drawing.Size(1611, 323);
            this.flowMembre.TabIndex = 0;
            // 
            // grpObjectif
            // 
            this.grpObjectif.Controls.Add(this.txtObjectif);
            this.grpObjectif.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpObjectif.Location = new System.Drawing.Point(30, 960);
            this.grpObjectif.Name = "grpObjectif";
            this.grpObjectif.Size = new System.Drawing.Size(790, 209);
            this.grpObjectif.TabIndex = 8;
            this.grpObjectif.TabStop = false;
            this.grpObjectif.Text = "Objectifs de capture";
            // 
            // txtObjectif
            // 
            this.txtObjectif.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObjectif.Location = new System.Drawing.Point(22, 48);
            this.txtObjectif.Multiline = true;
            this.txtObjectif.Name = "txtObjectif";
            this.txtObjectif.ReadOnly = true;
            this.txtObjectif.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObjectif.Size = new System.Drawing.Size(720, 155);
            this.txtObjectif.TabIndex = 1;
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
            this.lblChef.Size = new System.Drawing.Size(188, 61);
            this.lblChef.TabIndex = 11;
            this.lblChef.Text = "Chef : ";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(958, 1034);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(148, 88);
            this.button2.TabIndex = 13;
            this.button2.Text = "PDF";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btnAccueil
            // 
            this.btnAccueil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnAccueil.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAccueil.BackgroundImage")));
            this.btnAccueil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAccueil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccueil.Location = new System.Drawing.Point(1182, 1004);
            this.btnAccueil.Name = "btnAccueil";
            this.btnAccueil.Size = new System.Drawing.Size(173, 135);
            this.btnAccueil.TabIndex = 12;
            this.btnAccueil.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAccueil.UseVisualStyleBackColor = false;
            this.btnAccueil.Click += new System.EventHandler(this.btnAccueil_Click);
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1210, 1142);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 37);
            this.label1.TabIndex = 14;
            this.label1.Text = "Accueil";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Location = new System.Drawing.Point(1431, 980);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(173, 159);
            this.button1.TabIndex = 15;
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // grpJournal
            // 
            this.grpJournal.Controls.Add(this.label2);
            this.grpJournal.Controls.Add(this.button7);
            this.grpJournal.Controls.Add(this.lblDepense);
            this.grpJournal.Controls.Add(this.lblSomme);
            this.grpJournal.Controls.Add(this.grpDepense);
            this.grpJournal.Controls.Add(this.grpContact);
            this.grpJournal.Controls.Add(this.groupBox2);
            this.grpJournal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpJournal.Location = new System.Drawing.Point(0, 0);
            this.grpJournal.Name = "grpJournal";
            this.grpJournal.Size = new System.Drawing.Size(1680, 1179);
            this.grpJournal.TabIndex = 16;
            this.grpJournal.TabStop = false;
            this.grpJournal.Text = "Journal de bord";
            this.grpJournal.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblCommentaire);
            this.groupBox2.Controls.Add(this.lblDate);
            this.groupBox2.Controls.Add(this.btnDernier);
            this.groupBox2.Controls.Add(this.btnSuivant);
            this.groupBox2.Controls.Add(this.btnPrecedent);
            this.groupBox2.Controls.Add(this.btnPremier);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(52, 88);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1408, 289);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Evenements du journal";
            // 
            // grpContact
            // 
            this.grpContact.Controls.Add(this.dgvContacts);
            this.grpContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpContact.Location = new System.Drawing.Point(52, 383);
            this.grpContact.Name = "grpContact";
            this.grpContact.Size = new System.Drawing.Size(1222, 318);
            this.grpContact.TabIndex = 1;
            this.grpContact.TabStop = false;
            this.grpContact.Text = "Rencontre avec les informateurs";
            // 
            // btnPremier
            // 
            this.btnPremier.Location = new System.Drawing.Point(486, 209);
            this.btnPremier.Name = "btnPremier";
            this.btnPremier.Size = new System.Drawing.Size(101, 58);
            this.btnPremier.TabIndex = 0;
            this.btnPremier.Text = "<<";
            this.btnPremier.UseVisualStyleBackColor = true;
            this.btnPremier.Click += new System.EventHandler(this.btnPremier_Click);
            // 
            // btnPrecedent
            // 
            this.btnPrecedent.Location = new System.Drawing.Point(613, 209);
            this.btnPrecedent.Name = "btnPrecedent";
            this.btnPrecedent.Size = new System.Drawing.Size(101, 58);
            this.btnPrecedent.TabIndex = 1;
            this.btnPrecedent.Text = "<";
            this.btnPrecedent.UseVisualStyleBackColor = true;
            this.btnPrecedent.Click += new System.EventHandler(this.btnPrecedent_Click);
            // 
            // btnSuivant
            // 
            this.btnSuivant.Location = new System.Drawing.Point(733, 209);
            this.btnSuivant.Name = "btnSuivant";
            this.btnSuivant.Size = new System.Drawing.Size(101, 58);
            this.btnSuivant.TabIndex = 2;
            this.btnSuivant.Text = ">";
            this.btnSuivant.UseVisualStyleBackColor = true;
            this.btnSuivant.Click += new System.EventHandler(this.btnSuivant_Click);
            // 
            // btnDernier
            // 
            this.btnDernier.Location = new System.Drawing.Point(855, 209);
            this.btnDernier.Name = "btnDernier";
            this.btnDernier.Size = new System.Drawing.Size(101, 58);
            this.btnDernier.TabIndex = 3;
            this.btnDernier.Text = ">";
            this.btnDernier.UseVisualStyleBackColor = true;
            this.btnDernier.Click += new System.EventHandler(this.btnDernier_Click);
            // 
            // grpDepense
            // 
            this.grpDepense.Controls.Add(this.dgvDepenses);
            this.grpDepense.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDepense.Location = new System.Drawing.Point(52, 764);
            this.grpDepense.Name = "grpDepense";
            this.grpDepense.Size = new System.Drawing.Size(1222, 316);
            this.grpDepense.TabIndex = 2;
            this.grpDepense.TabStop = false;
            this.grpDepense.Text = "Dépenses effectuées";
            // 
            // dgvContacts
            // 
            this.dgvContacts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContacts.Location = new System.Drawing.Point(17, 67);
            this.dgvContacts.Name = "dgvContacts";
            this.dgvContacts.RowHeadersWidth = 82;
            this.dgvContacts.RowTemplate.Height = 33;
            this.dgvContacts.Size = new System.Drawing.Size(1180, 245);
            this.dgvContacts.TabIndex = 0;
            // 
            // dgvDepenses
            // 
            this.dgvDepenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDepenses.Location = new System.Drawing.Point(3, 40);
            this.dgvDepenses.Name = "dgvDepenses";
            this.dgvDepenses.RowHeadersWidth = 82;
            this.dgvDepenses.RowTemplate.Height = 33;
            this.dgvDepenses.Size = new System.Drawing.Size(1200, 270);
            this.dgvDepenses.TabIndex = 0;
            // 
            // lblSomme
            // 
            this.lblSomme.AutoSize = true;
            this.lblSomme.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSomme.Location = new System.Drawing.Point(62, 704);
            this.lblSomme.Name = "lblSomme";
            this.lblSomme.Size = new System.Drawing.Size(444, 42);
            this.lblSomme.TabIndex = 3;
            this.lblSomme.Text = "Total des sommes versé :";
            // 
            // lblDepense
            // 
            this.lblDepense.AutoSize = true;
            this.lblDepense.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepense.Location = new System.Drawing.Point(62, 1097);
            this.lblDepense.Name = "lblDepense";
            this.lblDepense.Size = new System.Drawing.Size(366, 42);
            this.lblDepense.TabIndex = 4;
            this.lblDepense.Text = "Total des dépenses :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1469, 1083);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 37);
            this.label2.TabIndex = 16;
            this.label2.Text = "Accueil";
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.button7.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button7.BackgroundImage")));
            this.button7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button7.Location = new System.Drawing.Point(1441, 945);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(173, 135);
            this.button7.TabIndex = 15;
            this.button7.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(42, 64);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(84, 37);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Date";
            // 
            // lblCommentaire
            // 
            this.lblCommentaire.AutoSize = true;
            this.lblCommentaire.Location = new System.Drawing.Point(250, 64);
            this.lblCommentaire.Name = "lblCommentaire";
            this.lblCommentaire.Size = new System.Drawing.Size(95, 37);
            this.lblCommentaire.TabIndex = 5;
            this.lblCommentaire.Text = "Texte";
            // 
            // visionMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1692, 1181);
            this.Controls.Add(this.grpJournal);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnAccueil);
            this.Controls.Add(this.lblChef);
            this.Controls.Add(this.lblJournal);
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
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VisionMission";
            this.Load += new System.EventHandler(this.visionMission_Load);
            this.grpFeuilleRoute.ResumeLayout(false);
            this.grpFeuilleRoute.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.grpObjectif.ResumeLayout(false);
            this.grpObjectif.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMission)).EndInit();
            this.grpJournal.ResumeLayout(false);
            this.grpJournal.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grpContact.ResumeLayout(false);
            this.grpDepense.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContacts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepenses)).EndInit();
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
        private System.Windows.Forms.Label lblJournal;
        private System.Windows.Forms.Label lblChef;
        private System.Windows.Forms.Button btnAccueil;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.FlowLayoutPanel flowMembre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox grpJournal;
        private System.Windows.Forms.GroupBox grpContact;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblSomme;
        private System.Windows.Forms.GroupBox grpDepense;
        private System.Windows.Forms.DataGridView dgvDepenses;
        private System.Windows.Forms.DataGridView dgvContacts;
        private System.Windows.Forms.Button btnDernier;
        private System.Windows.Forms.Button btnSuivant;
        private System.Windows.Forms.Button btnPrecedent;
        private System.Windows.Forms.Button btnPremier;
        private System.Windows.Forms.Label lblDepense;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Label lblCommentaire;
        private System.Windows.Forms.Label lblDate;
    }
}

