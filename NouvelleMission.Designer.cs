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
            this.grpMission = new System.Windows.Forms.GroupBox();
            this.dateDepart = new System.Windows.Forms.DateTimePicker();
            this.dateRetour = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.txtObjectif = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNbPrsn = new System.Windows.Forms.TextBox();
            this.lblBudget = new System.Windows.Forms.Label();
            this.lblObjectif = new System.Windows.Forms.Label();
            this.lblNbPrsn = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDateDepart = new System.Windows.Forms.Label();
            this.lblParametreMission = new System.Windows.Forms.Label();
            this.cboChefMission = new System.Windows.Forms.ComboBox();
            this.lblChefMission = new System.Windows.Forms.Label();
            this.lblNomMission = new System.Windows.Forms.Label();
            this.btnValiderMission = new System.Windows.Forms.Button();
            this.btnValider = new System.Windows.Forms.Button();
            this.cboPlanete = new System.Windows.Forms.ComboBox();
            this.lblPlanete = new System.Windows.Forms.Label();
            this.grpMission.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMission
            // 
            this.grpMission.Controls.Add(this.dateDepart);
            this.grpMission.Controls.Add(this.dateRetour);
            this.grpMission.Controls.Add(this.label4);
            this.grpMission.Controls.Add(this.txtBudget);
            this.grpMission.Controls.Add(this.txtObjectif);
            this.grpMission.Controls.Add(this.label3);
            this.grpMission.Controls.Add(this.txtNbPrsn);
            this.grpMission.Controls.Add(this.lblBudget);
            this.grpMission.Controls.Add(this.lblObjectif);
            this.grpMission.Controls.Add(this.lblNbPrsn);
            this.grpMission.Controls.Add(this.textBox1);
            this.grpMission.Controls.Add(this.label2);
            this.grpMission.Controls.Add(this.label1);
            this.grpMission.Controls.Add(this.lblDateDepart);
            this.grpMission.Controls.Add(this.lblParametreMission);
            this.grpMission.Controls.Add(this.cboChefMission);
            this.grpMission.Controls.Add(this.lblChefMission);
            this.grpMission.Controls.Add(this.lblNomMission);
            this.grpMission.Controls.Add(this.btnValiderMission);
            this.grpMission.Controls.Add(this.btnValider);
            this.grpMission.Controls.Add(this.cboPlanete);
            this.grpMission.Controls.Add(this.lblPlanete);
            this.grpMission.Location = new System.Drawing.Point(12, 12);
            this.grpMission.Name = "grpMission";
            this.grpMission.Size = new System.Drawing.Size(1038, 971);
            this.grpMission.TabIndex = 0;
            this.grpMission.TabStop = false;
            this.grpMission.Text = "Nouvelle mission";
            this.grpMission.Enter += new System.EventHandler(this.grpMission_Enter);
            // 
            // dateDepart
            // 
            this.dateDepart.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateDepart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateDepart.Location = new System.Drawing.Point(311, 426);
            this.dateDepart.Name = "dateDepart";
            this.dateDepart.Size = new System.Drawing.Size(369, 35);
            this.dateDepart.TabIndex = 21;
            // 
            // dateRetour
            // 
            this.dateRetour.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateRetour.Location = new System.Drawing.Point(311, 502);
            this.dateRetour.Name = "dateRetour";
            this.dateRetour.Size = new System.Drawing.Size(369, 35);
            this.dateRetour.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(398, 915);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 29);
            this.label4.TabIndex = 19;
            this.label4.Text = "€";
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(308, 915);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(84, 31);
            this.txtBudget.TabIndex = 18;
            // 
            // txtObjectif
            // 
            this.txtObjectif.Location = new System.Drawing.Point(308, 857);
            this.txtObjectif.Name = "txtObjectif";
            this.txtObjectif.Size = new System.Drawing.Size(58, 31);
            this.txtObjectif.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(375, 794);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 29);
            this.label3.TabIndex = 16;
            this.label3.Text = "personnes";
            // 
            // txtNbPrsn
            // 
            this.txtNbPrsn.Location = new System.Drawing.Point(311, 792);
            this.txtNbPrsn.Name = "txtNbPrsn";
            this.txtNbPrsn.Size = new System.Drawing.Size(58, 31);
            this.txtNbPrsn.TabIndex = 15;
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBudget.Location = new System.Drawing.Point(84, 915);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(90, 29);
            this.lblBudget.TabIndex = 14;
            this.lblBudget.Text = "Budget";
            // 
            // lblObjectif
            // 
            this.lblObjectif.AutoSize = true;
            this.lblObjectif.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObjectif.Location = new System.Drawing.Point(84, 857);
            this.lblObjectif.Name = "lblObjectif";
            this.lblObjectif.Size = new System.Drawing.Size(191, 29);
            this.lblObjectif.TabIndex = 13;
            this.lblObjectif.Text = "Objectif DataBaz";
            // 
            // lblNbPrsn
            // 
            this.lblNbPrsn.AutoSize = true;
            this.lblNbPrsn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNbPrsn.Location = new System.Drawing.Point(84, 792);
            this.lblNbPrsn.Name = "lblNbPrsn";
            this.lblNbPrsn.Size = new System.Drawing.Size(221, 29);
            this.lblNbPrsn.TabIndex = 12;
            this.lblNbPrsn.Text = "Nombres membres";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(89, 617);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(523, 157);
            this.textBox1.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(84, 576);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(182, 29);
            this.label2.TabIndex = 10;
            this.label2.Text = "Feuille de route";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(84, 502);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 29);
            this.label1.TabIndex = 9;
            this.label1.Text = "Date Retour";
            // 
            // lblDateDepart
            // 
            this.lblDateDepart.AutoSize = true;
            this.lblDateDepart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateDepart.Location = new System.Drawing.Point(84, 426);
            this.lblDateDepart.Name = "lblDateDepart";
            this.lblDateDepart.Size = new System.Drawing.Size(141, 29);
            this.lblDateDepart.TabIndex = 8;
            this.lblDateDepart.Text = "Date Départ";
            // 
            // lblParametreMission
            // 
            this.lblParametreMission.AutoSize = true;
            this.lblParametreMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblParametreMission.Location = new System.Drawing.Point(60, 366);
            this.lblParametreMission.Name = "lblParametreMission";
            this.lblParametreMission.Size = new System.Drawing.Size(306, 29);
            this.lblParametreMission.TabIndex = 7;
            this.lblParametreMission.Text = "3 - Paramètre de la mission";
            // 
            // cboChefMission
            // 
            this.cboChefMission.FormattingEnabled = true;
            this.cboChefMission.Location = new System.Drawing.Point(65, 291);
            this.cboChefMission.Name = "cboChefMission";
            this.cboChefMission.Size = new System.Drawing.Size(413, 33);
            this.cboChefMission.TabIndex = 6;
            // 
            // lblChefMission
            // 
            this.lblChefMission.AutoSize = true;
            this.lblChefMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChefMission.Location = new System.Drawing.Point(60, 246);
            this.lblChefMission.Name = "lblChefMission";
            this.lblChefMission.Size = new System.Drawing.Size(314, 29);
            this.lblChefMission.TabIndex = 5;
            this.lblChefMission.Text = "2 - Choix du chef de mission";
            this.lblChefMission.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblNomMission
            // 
            this.lblNomMission.AutoSize = true;
            this.lblNomMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomMission.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblNomMission.Location = new System.Drawing.Point(60, 161);
            this.lblNomMission.Name = "lblNomMission";
            this.lblNomMission.Size = new System.Drawing.Size(382, 51);
            this.lblNomMission.TabIndex = 4;
            this.lblNomMission.Text = "Nom de mission : ";
            this.lblNomMission.Click += new System.EventHandler(this.lblNomMission_Click);
            // 
            // btnValiderMission
            // 
            this.btnValiderMission.Location = new System.Drawing.Point(767, 887);
            this.btnValiderMission.Name = "btnValiderMission";
            this.btnValiderMission.Size = new System.Drawing.Size(213, 52);
            this.btnValiderMission.TabIndex = 3;
            this.btnValiderMission.Text = "Valider la mission";
            this.btnValiderMission.UseVisualStyleBackColor = true;
            // 
            // btnValider
            // 
            this.btnValider.Location = new System.Drawing.Point(409, 95);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(127, 39);
            this.btnValider.TabIndex = 2;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = true;
            // 
            // cboPlanete
            // 
            this.cboPlanete.FormattingEnabled = true;
            this.cboPlanete.Location = new System.Drawing.Point(65, 99);
            this.cboPlanete.Name = "cboPlanete";
            this.cboPlanete.Size = new System.Drawing.Size(281, 33);
            this.cboPlanete.TabIndex = 1;
            this.cboPlanete.SelectedIndexChanged += new System.EventHandler(this.cboPlanete_SelectedIndexChanged);
            // 
            // lblPlanete
            // 
            this.lblPlanete.AutoSize = true;
            this.lblPlanete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlanete.Location = new System.Drawing.Point(60, 52);
            this.lblPlanete.Name = "lblPlanete";
            this.lblPlanete.Size = new System.Drawing.Size(227, 29);
            this.lblPlanete.TabIndex = 0;
            this.lblPlanete.Text = "1 - Choix de planète";
            this.lblPlanete.Click += new System.EventHandler(this.lblPlanete_Click);
            // 
            // NouvelleMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 983);
            this.Controls.Add(this.grpMission);
            this.Name = "NouvelleMission";
            this.Text = "Création d\'une nouvelle mission";
            this.Load += new System.EventHandler(this.NouvelleMission_Load);
            this.grpMission.ResumeLayout(false);
            this.grpMission.PerformLayout();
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
        private System.Windows.Forms.Label lblDateDepart;
        private System.Windows.Forms.Label lblParametreMission;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNbPrsn;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Label lblObjectif;
        private System.Windows.Forms.Label lblNbPrsn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.TextBox txtObjectif;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateDepart;
        private System.Windows.Forms.DateTimePicker dateRetour;
    }
}