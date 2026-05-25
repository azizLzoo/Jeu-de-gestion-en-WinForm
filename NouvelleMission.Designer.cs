namespace ProjetStargate
{
    partial class NouvelleMission
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpMission = new System.Windows.Forms.GroupBox();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cboChefMission = new System.Windows.Forms.ComboBox();
            this.lblChefMission = new System.Windows.Forms.Label();
            this.lblNomMission = new System.Windows.Forms.Label();
            this.btnValiderMission = new System.Windows.Forms.Button();
            this.btnValider = new System.Windows.Forms.Button();
            this.cboPlanete = new System.Windows.Forms.ComboBox();
            this.lblPlanete = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpMission.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // grpMission
            // 
            this.grpMission.Controls.Add(this.btnAnnuler);
            this.grpMission.Controls.Add(this.label1);
            this.grpMission.Controls.Add(this.cboChefMission);
            this.grpMission.Controls.Add(this.lblChefMission);
            this.grpMission.Controls.Add(this.lblNomMission);
            this.grpMission.Controls.Add(this.btnValiderMission);
            this.grpMission.Controls.Add(this.btnValider);
            this.grpMission.Controls.Add(this.cboPlanete);
            this.grpMission.Controls.Add(this.lblPlanete);
            this.grpMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMission.Location = new System.Drawing.Point(12, 12);
            this.grpMission.Name = "grpMission";
            this.grpMission.Size = new System.Drawing.Size(1082, 573);
            this.grpMission.TabIndex = 0;
            this.grpMission.TabStop = false;
            this.grpMission.Text = "Nouvelle mission";
            this.grpMission.Enter += new System.EventHandler(this.grpMission_Enter);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnAnnuler.Location = new System.Drawing.Point(902, 491);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(174, 48);
            this.btnAnnuler.TabIndex = 8;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(446, 160);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 51);
            this.label1.TabIndex = 7;
            this.label1.Text = "nom";
            this.label1.Visible = false;
            // 
            // cboChefMission
            // 
            this.cboChefMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboChefMission.FormattingEnabled = true;
            this.cboChefMission.Location = new System.Drawing.Point(66, 348);
            this.cboChefMission.Name = "cboChefMission";
            this.cboChefMission.Size = new System.Drawing.Size(509, 39);
            this.cboChefMission.TabIndex = 6;
            // 
            // lblChefMission
            // 
            this.lblChefMission.AutoSize = true;
            this.lblChefMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChefMission.Location = new System.Drawing.Point(60, 302);
            this.lblChefMission.Name = "lblChefMission";
            this.lblChefMission.Size = new System.Drawing.Size(420, 37);
            this.lblChefMission.TabIndex = 5;
            this.lblChefMission.Text = "2 - Choix du chef de mission";
            this.lblChefMission.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblNomMission
            // 
            this.lblNomMission.AutoSize = true;
            this.lblNomMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomMission.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblNomMission.Location = new System.Drawing.Point(58, 160);
            this.lblNomMission.Name = "lblNomMission";
            this.lblNomMission.Size = new System.Drawing.Size(382, 51);
            this.lblNomMission.TabIndex = 4;
            this.lblNomMission.Text = "Nom de mission : ";
            this.lblNomMission.Click += new System.EventHandler(this.lblNomMission_Click);
            // 
            // btnValiderMission
            // 
            this.btnValiderMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnValiderMission.Location = new System.Drawing.Point(610, 342);
            this.btnValiderMission.Name = "btnValiderMission";
            this.btnValiderMission.Size = new System.Drawing.Size(174, 48);
            this.btnValiderMission.TabIndex = 3;
            this.btnValiderMission.Text = "Valider";
            this.btnValiderMission.UseVisualStyleBackColor = true;
            this.btnValiderMission.Click += new System.EventHandler(this.btnValiderMission_Click);
            // 
            // btnValider
            // 
            this.btnValider.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnValider.Location = new System.Drawing.Point(907, 167);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(169, 46);
            this.btnValider.TabIndex = 2;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = true;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // cboPlanete
            // 
            this.cboPlanete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPlanete.FormattingEnabled = true;
            this.cboPlanete.Location = new System.Drawing.Point(66, 95);
            this.cboPlanete.Name = "cboPlanete";
            this.cboPlanete.Size = new System.Drawing.Size(456, 39);
            this.cboPlanete.TabIndex = 1;
            this.cboPlanete.SelectedIndexChanged += new System.EventHandler(this.cboPlanete_SelectedIndexChanged);
            // 
            // lblPlanete
            // 
            this.lblPlanete.AutoSize = true;
            this.lblPlanete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlanete.Location = new System.Drawing.Point(60, 52);
            this.lblPlanete.Name = "lblPlanete";
            this.lblPlanete.Size = new System.Drawing.Size(299, 37);
            this.lblPlanete.TabIndex = 0;
            this.lblPlanete.Text = "1 - Choix de planète";
            this.lblPlanete.Click += new System.EventHandler(this.lblPlanete_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // NouvelleMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1116, 597);
            this.Controls.Add(this.grpMission);
            this.Name = "NouvelleMission";
            this.Text = "Création d\'une nouvelle mission";
            this.Load += new System.EventHandler(this.NouvelleMission_Load);
            this.grpMission.ResumeLayout(false);
            this.grpMission.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMission;
        private System.Windows.Forms.Label lblPlanete;
        private System.Windows.Forms.Label lblNomMission;
        private System.Windows.Forms.Button btnValiderMission;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.ComboBox cboPlanete;
        private System.Windows.Forms.Label lblChefMission;
        private System.Windows.Forms.ComboBox cboChefMission;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}