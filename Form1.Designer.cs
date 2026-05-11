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
            this.button2 = new System.Windows.Forms.Button();
            this.btnTableau = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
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
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(659, 238);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(187, 65);
            this.button2.TabIndex = 1;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btnTableau
            // 
            this.btnTableau.Location = new System.Drawing.Point(337, 338);
            this.btnTableau.Name = "btnTableau";
            this.btnTableau.Size = new System.Drawing.Size(210, 97);
            this.btnTableau.TabIndex = 2;
            this.btnTableau.Text = "Tableau de bord";
            this.btnTableau.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(162, 250);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(187, 65);
            this.button4.TabIndex = 3;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(932, 338);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(206, 65);
            this.button5.TabIndex = 4;
            this.button5.Text = "button5";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1124, 696);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnTableau);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnMission);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMission;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnTableau;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
    }
}

